using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.Editor
{
    public class GridMapPainterWindow : EditorWindow
    {
        [SerializeField] private Transform mapRoot;
        [SerializeField] private GameObject[] prefabs = new GameObject[0];
        [SerializeField] private int selectedPrefab;
        [SerializeField] private Vector2 cellSize = Vector2.one;
        [SerializeField] private float height;
        [SerializeField] private int rotation;
        [SerializeField] private bool eraseMode;

        private readonly Dictionary<Vector2Int, List<GameObject>> _occupants = new();
        private readonly HashSet<Vector2Int> _visited = new();
        private bool _painting;
        private bool _erasingStroke;
        private int _undoGroup = -1;
        private int _strokeControl;
        private Vector2Int _previousCell;
        private Vector2 _scroll;

        [MenuItem("Tools/KYM/격자 맵 페인터")]
        private static void Open()
        {
            GetWindow<GridMapPainterWindow>("격자 맵 페인터");
        }

        private void OnEnable()
        {
            LoadSettings();
            SceneView.duringSceneGui += DuringSceneGUI;
            Undo.undoRedoPerformed += HandleUndoRedo;
            EditorSceneManager.sceneOpened += HandleSceneOpened;
            EditorSceneManager.sceneSaved += HandleSceneSaved;
            EditorApplication.delayCall += RestoreRoot;
        }

        private void OnDisable()
        {
            EndStroke();
            SaveSettings();
            _painting = false;
            SceneView.duringSceneGui -= DuringSceneGUI;
            Undo.undoRedoPerformed -= HandleUndoRedo;
            EditorSceneManager.sceneOpened -= HandleSceneOpened;
            EditorSceneManager.sceneSaved -= HandleSceneSaved;
            EditorApplication.delayCall -= RestoreRoot;
            SceneView.RepaintAll();
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUI.BeginChangeCheck();
            Transform previousRoot = mapRoot;
            mapRoot = (Transform)EditorGUILayout.ObjectField("맵 부모", mapRoot, typeof(Transform), true);
            if (GUILayout.Button("빈 맵 부모 생성"))
                CreateRoot();

            cellSize = EditorGUILayout.Vector2Field("격자 크기 (X / Z)", cellSize);
            cellSize.x = Mathf.Max(0.01f, cellSize.x);
            cellSize.y = Mathf.Max(0.01f, cellSize.y);
            height = EditorGUILayout.FloatField("배치 높이 (부모 기준)", height);
            rotation = EditorGUILayout.IntSlider("Y 회전 (90도 단위)", rotation, 0, 3);
            eraseMode = EditorGUILayout.Toggle("지우개 모드", eraseMode);

            SerializedObject settings = new SerializedObject(this);
            settings.Update();
            EditorGUILayout.PropertyField(settings.FindProperty(nameof(prefabs)), new GUIContent("프리팹 목록"), true);
            settings.ApplyModifiedProperties();

            if (prefabs.Length > 0)
            {
                string[] names = new string[prefabs.Length];
                for (int i = 0; i < prefabs.Length; i++)
                    names[i] = prefabs[i] != null ? prefabs[i].name : "미지정";
                selectedPrefab = EditorGUILayout.Popup("선택한 프리팹",
                    Mathf.Clamp(selectedPrefab, 0, prefabs.Length - 1), names);
            }

            if (EditorGUI.EndChangeCheck())
            {
                EndStroke();
                SaveSettings(previousRoot != mapRoot);
                SceneView.RepaintAll();
            }

            bool validRoot = IsRootValid();
            using (new EditorGUI.DisabledScope(!validRoot || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                bool next = GUILayout.Toggle(_painting, _painting ? "배치 모드 종료" : "배치 모드 시작", "Button");
                if (next != _painting)
                {
                    EndStroke();
                    _painting = next;
                    SceneView.RepaintAll();
                }
            }

            if (!validRoot)
                EditorGUILayout.HelpBox("씬의 빈 오브젝트를 맵 부모로 지정하거나 새로 생성하세요.", MessageType.Info);
            EditorGUILayout.HelpBox(
                "Scene 뷰에서 좌클릭·드래그: 배치 / Shift: 지우기 / R: 90도 회전 / Esc: 종료\n"
                + "Alt와 마우스 중간·오른쪽 버튼은 기존 뷰 조작에 사용합니다.\n"
                + "맵 부모의 직접 자식만 편집합니다. 바닥·벽·장식은 부모를 따로 사용하세요.\n"
                + "프리팹의 피벗을 칸 중심에 배치하며, 크기는 자동 변경하지 않습니다.", MessageType.None);
            EditorGUILayout.EndScrollView();
        }

        private bool IsRootValid()
        {
            return mapRoot != null && !EditorUtility.IsPersistent(mapRoot)
                && mapRoot.gameObject.scene.IsValid() && mapRoot.gameObject.scene.isLoaded
                && PrefabStageUtility.GetCurrentPrefabStage() == null;
        }

        private void CreateRoot()
        {
            EndStroke();
            GameObject root = new GameObject("격자 맵");
            Undo.RegisterCreatedObjectUndo(root, "맵 부모 생성");
            mapRoot = root.transform;
            Selection.activeGameObject = root;
            SaveSettings(true);
        }

        private GameObject SelectedPrefab => prefabs.Length > 0
            ? prefabs[Mathf.Clamp(selectedPrefab, 0, prefabs.Length - 1)] : null;

        private void DuringSceneGUI(SceneView view)
        {
            if (!_painting || !IsRootValid() || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EndStroke();
                return;
            }

            Event input = Event.current;
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (input.type == EventType.Layout && !input.alt)
                HandleUtility.AddDefaultControl(control);

            if (input.type == EventType.KeyDown && !input.control && !input.command && !input.alt)
            {
                if (input.keyCode == KeyCode.Escape)
                {
                    EndStroke();
                    _painting = false;
                    input.Use();
                    Repaint();
                    view.Repaint();
                    return;
                }
                if (input.keyCode == KeyCode.R)
                {
                    EndStroke();
                    rotation = (rotation + 1) % 4;
                    SaveSettings();
                    input.Use();
                    Repaint();
                }
            }

            if (input.rawType == EventType.MouseUp && input.button == 0 && _undoGroup >= 0)
            {
                EndStroke();
                input.Use();
                return;
            }

            Plane plane = new Plane(mapRoot.up, mapRoot.TransformPoint(new Vector3(0f, height, 0f)));
            Ray ray = HandleUtility.GUIPointToWorldRay(input.mousePosition);
            if (!plane.Raycast(ray, out float distance)) return;
            Vector3 local = mapRoot.InverseTransformPoint(ray.GetPoint(distance));
            Vector2Int cell = new Vector2Int(Mathf.RoundToInt(local.x / cellSize.x), Mathf.RoundToInt(local.z / cellSize.y));
            bool erasing = eraseMode || input.shift;
            if (input.type == EventType.Repaint)
                DrawGrid(cell, erasing);

            if (input.alt || input.button != 0) return;
            EventType eventType = input.GetTypeForControl(control);
            if (eventType == EventType.MouseDown && HandleUtility.nearestControl == control
                && GUIUtility.hotControl == 0)
            {
                if (!erasing && (SelectedPrefab == null || !PrefabUtility.IsPartOfPrefabAsset(SelectedPrefab)))
                {
                    ShowNotification(new GUIContent("프리팹 목록에서 Project의 프리팹 에셋을 선택하세요."));
                    return;
                }
                BeginStroke(control, cell, erasing);
                PaintCell(cell);
                input.Use();
            }
            else if (eventType == EventType.MouseDrag && _undoGroup >= 0 && GUIUtility.hotControl == _strokeControl)
            {
                PaintLine(_previousCell, cell);
                _previousCell = cell;
                input.Use();
            }
            if (input.type == EventType.MouseMove || input.type == EventType.Used)
                view.Repaint();
        }

        private void DrawGrid(Vector2Int cell, bool erasing)
        {
            using (new Handles.DrawingScope(mapRoot.localToWorldMatrix))
            {
                Handles.color = new Color(1f, 1f, 1f, 0.15f);
                const int radius = 8;
                float minX = (cell.x - radius - 0.5f) * cellSize.x;
                float maxX = (cell.x + radius + 0.5f) * cellSize.x;
                float minZ = (cell.y - radius - 0.5f) * cellSize.y;
                float maxZ = (cell.y + radius + 0.5f) * cellSize.y;
                for (int i = -radius; i <= radius + 1; i++)
                {
                    float x = (cell.x + i - 0.5f) * cellSize.x;
                    float z = (cell.y + i - 0.5f) * cellSize.y;
                    Handles.DrawLine(new Vector3(x, height, minZ), new Vector3(x, height, maxZ));
                    Handles.DrawLine(new Vector3(minX, height, z), new Vector3(maxX, height, z));
                }
                Handles.color = erasing ? Color.red : Color.cyan;
                Vector3 center = CellPosition(cell);
                Handles.DrawWireCube(center, new Vector3(cellSize.x, 0.02f, cellSize.y));
                Vector3 forward = Quaternion.Euler(0f, rotation * 90f, 0f) * Vector3.forward;
                Handles.DrawLine(center, center + forward * Mathf.Min(cellSize.x, cellSize.y) * 0.45f);
                Handles.Label(center, erasing ? "지우기" : $"{SelectedPrefab?.name} / {rotation * 90}°");
            }
        }

        private Vector3 CellPosition(Vector2Int cell) => new Vector3(cell.x * cellSize.x, height, cell.y * cellSize.y);

        private void BeginStroke(int control, Vector2Int cell, bool erasing)
        {
            Undo.IncrementCurrentGroup();
            _undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(erasing ? "격자 타일 지우기" : "격자 타일 배치");
            _strokeControl = control;
            GUIUtility.hotControl = control;
            _erasingStroke = erasing;
            _previousCell = cell;
            _visited.Clear();
            _occupants.Clear();
            foreach (Transform child in mapRoot)
            {
                Vector3 position = child.localPosition;
                Vector2Int key = new Vector2Int(Mathf.RoundToInt(position.x / cellSize.x), Mathf.RoundToInt(position.z / cellSize.y));
                if ((position - CellPosition(key)).sqrMagnitude > 0.0001f) continue;
                if (!_occupants.TryGetValue(key, out List<GameObject> objects))
                    _occupants.Add(key, objects = new List<GameObject>());
                objects.Add(child.gameObject);
            }
        }

        private void PaintLine(Vector2Int from, Vector2Int to)
        {
            int steps = Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y));
            for (int i = 1; i <= steps; i++)
            {
                float t = (float)i / steps;
                PaintCell(new Vector2Int(Mathf.RoundToInt(Mathf.Lerp(from.x, to.x, t)),
                    Mathf.RoundToInt(Mathf.Lerp(from.y, to.y, t))));
            }
        }

        private void PaintCell(Vector2Int cell)
        {
            if (!_visited.Add(cell)) return;
            bool occupied = _occupants.TryGetValue(cell, out List<GameObject> objects);
            if (_erasingStroke)
            {
                if (!occupied) return;
                foreach (GameObject instance in objects)
                    Undo.DestroyObjectImmediate(instance);
                _occupants.Remove(cell);
            }
            else
            {
                if (occupied) return;
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(SelectedPrefab, mapRoot);
                instance.transform.localPosition = CellPosition(cell);
                instance.transform.localRotation = Quaternion.Euler(0f, rotation * 90f, 0f) * SelectedPrefab.transform.localRotation;
                instance.transform.localScale = SelectedPrefab.transform.localScale;
                Undo.RegisterCreatedObjectUndo(instance, "격자 타일 배치");
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
                _occupants.Add(cell, new List<GameObject> { instance });
            }
            EditorSceneManager.MarkSceneDirty(mapRoot.gameObject.scene);
        }

        private void EndStroke()
        {
            if (_undoGroup < 0) return;
            Undo.CollapseUndoOperations(_undoGroup);
            _undoGroup = -1;
            if (GUIUtility.hotControl == _strokeControl)
                GUIUtility.hotControl = 0;
            _visited.Clear();
            _occupants.Clear();
        }

        private void HandleUndoRedo()
        {
            EndStroke();
            SceneView.RepaintAll();
        }

        private void SaveSettings(bool updateRoot = false)
        {
            GridMapPainterSettings settings = GridMapPainterSettings.instance;
            if (mapRoot != null)
                settings.rootId = GlobalObjectId.GetGlobalObjectIdSlow(mapRoot).ToString();
            else if (updateRoot)
                settings.rootId = string.Empty;

            settings.prefabGuids = new string[prefabs.Length];
            for (int i = 0; i < prefabs.Length; i++)
                settings.prefabGuids[i] = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(prefabs[i]));
            settings.selectedPrefab = selectedPrefab;
            settings.cellSize = cellSize;
            settings.height = height;
            settings.rotation = rotation;
            settings.eraseMode = eraseMode;
            settings.hasSaved = true;
            settings.SaveToDisk();
        }

        private void LoadSettings()
        {
            GridMapPainterSettings settings = GridMapPainterSettings.instance;
            // 최초 적용 시 이미 열려 있던 창의 설정을 보존한다.
            if (!settings.hasSaved) return;

            prefabs = new GameObject[settings.prefabGuids.Length];
            for (int i = 0; i < prefabs.Length; i++)
                prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(settings.prefabGuids[i]));
            selectedPrefab = settings.selectedPrefab;
            cellSize = settings.cellSize;
            height = settings.height;
            rotation = settings.rotation;
            eraseMode = settings.eraseMode;
            RestoreRoot();
        }

        private void RestoreRoot()
        {
            if (mapRoot != null) return;
            string rootId = GridMapPainterSettings.instance.rootId;
            if (!string.IsNullOrEmpty(rootId) && GlobalObjectId.TryParse(rootId, out GlobalObjectId id))
                mapRoot = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as Transform;
            Repaint();
        }

        private void HandleSceneOpened(Scene scene, OpenSceneMode mode) => RestoreRoot();

        private void HandleSceneSaved(Scene scene)
        {
            if (mapRoot != null && mapRoot.gameObject.scene == scene)
                SaveSettings();
        }
    }
}
