using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.Editor
{
    public sealed class PropPainterWindow : EditorWindow
    {
        [SerializeField] private PropPlacementOptions options = new();
        [SerializeField] private Transform outputParent;
        private readonly List<PropPlacementBatch> _batches = new();
        private PropPlacementEngine _engine;
        private PropPlacementBatch _stroke;
        private Scene _scene;
        private Vector3 _lastPoint;
        private Vector2 _scroll;
        private int _control;
        private int _strokeIndex;
        private bool _painting;
        private string _status = "프리팹을 등록하고 배치할 플랫폼 또는 부모를 선택하세요.";
        private bool _advanced;

        [MenuItem("Tools/KYM/프랍 브러시")]
        public static void Open() => GetWindow<PropPainterWindow>("프랍 브러시");

        private void OnEnable()
        {
            minSize = new Vector2(360, 500);
            options = JsonUtility.FromJson<PropPlacementOptions>(JsonUtility.ToJson(PropPlacementSettings.instance.options)) ?? new();
            if (!string.IsNullOrEmpty(PropPlacementSettings.instance.parentId) &&
                GlobalObjectId.TryParse(PropPlacementSettings.instance.parentId, out var id))
                outputParent = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as Transform;
            SceneView.duringSceneGui += DuringSceneGUI;
            Undo.undoRedoPerformed += HandleUndoRedo;
            EditorApplication.playModeStateChanged += HandlePlayMode;
        }

        private void OnDisable()
        {
            CancelPreview();
            SaveSettings();
            SceneView.duringSceneGui -= DuringSceneGUI;
            Undo.undoRedoPerformed -= HandleUndoRedo;
            EditorApplication.playModeStateChanged -= HandlePlayMode;
        }

        private void HandlePlayMode(PlayModeStateChange state) { CancelPreview(); _painting = false; }
        private void HandleUndoRedo() { CancelPreview(); Repaint(); }
        private void OnSelectionChange() { if (_stroke == null) _engine = null; Repaint(); }

        private void SaveSettings()
        {
            var saved = PropPlacementSettings.instance;
            saved.options = options;
            saved.parentId = outputParent != null ? GlobalObjectId.GetGlobalObjectIdSlow(outputParent).ToString() : "";
            saved.SaveToDisk();
        }

        private bool ValidScene => !EditorApplication.isPlayingOrWillChangePlaymode &&
            PrefabStageUtility.GetCurrentPrefabStage() == null && SceneManager.GetActiveScene().isLoaded;
        private IEnumerable<PropPlacement> Pending => _batches.SelectMany(b => b.Items);

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.LabelField("프리팹 목록 · 배치 비중", EditorStyles.boldLabel);
            for (int i = 0; i < options.prefabs.Count; i++)
            {
                var entry = options.prefabs[i];
                EditorGUILayout.BeginHorizontal();
                var picked = (GameObject)EditorGUILayout.ObjectField(entry.prefab, typeof(GameObject), false);
                if (picked == null || PrefabUtility.IsPartOfPrefabAsset(picked)) entry.prefab = picked;
                entry.weight = EditorGUILayout.FloatField(entry.weight, GUILayout.Width(48));
                if (GUILayout.Button("삭제", GUILayout.Width(42))) { options.prefabs.RemoveAt(i); i--; }
                EditorGUILayout.EndHorizontal();
            }
            Rect drop = GUILayoutUtility.GetRect(0, 42, GUILayout.ExpandWidth(true));
            GUI.Box(drop, "여기에 여러 프리팹을 드래그해서 등록");
            HandleDrop(drop);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("빈 항목 추가")) options.prefabs.Add(new PropPrefabEntry());
            if (GUILayout.Button("기존 풀 3종 등록")) AddTutorialGrass();
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("배치", EditorStyles.boldLabel);
            outputParent = (Transform)EditorGUILayout.ObjectField("생성할 부모 (선택)", outputParent, typeof(Transform), true);
            options.brushRadius = EditorGUILayout.FloatField("브러시 반경 (m)", options.brushRadius);
            options.strokeSpacing = EditorGUILayout.FloatField("드래그 배치 간격 (m)", options.strokeSpacing);
            options.density = EditorGUILayout.FloatField("밀도 (개 / ㎡ / 도장)", options.density);
            options.brushSelectedOnly = EditorGUILayout.Toggle("브러시도 선택 표면만", options.brushSelectedOnly);
            options.count = EditorGUILayout.IntField("자동 배치 개수", options.count);
            options.minimumGap = EditorGUILayout.FloatField("프랍 사이 최소 여유 (m)", options.minimumGap);
            options.clustering = EditorGUILayout.Slider("군집 정도", options.clustering, 0, 1);
            options.scaleRange = EditorGUILayout.Vector2Field("크기 배율 범위", options.scaleRange);
            options.yawRange = EditorGUILayout.Vector2Field("Y 회전 범위 (도)", options.yawRange);
            options.seed = EditorGUILayout.IntField("랜덤 시드", options.seed);
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("표면 및 장애물", EditorStyles.boldLabel);
            options.surfaceMask = LayerField("배치 표면 레이어", options.surfaceMask);
            options.obstacleMask = LayerField("장애물 검사 레이어", options.obstacleMask);
            options.maxSlope = EditorGUILayout.Slider("최대 경사 (도)", options.maxSlope, 0, 85);
            options.edgeMargin = EditorGUILayout.FloatField("가장자리 여유 (m)", options.edgeMargin);
            options.obstacleGap = EditorGUILayout.FloatField("장애물 여유 (m)", options.obstacleGap);
            options.correctPivot = EditorGUILayout.Toggle("프랍 바닥을 표면에 맞춤", options.correctPivot);
            options.surfaceOffset = EditorGUILayout.FloatField("표면 오프셋 (m)", options.surfaceOffset);
            options.alignToSurface = EditorGUILayout.Toggle("표면 기울기에 맞춰 회전", options.alignToSurface);
            _advanced = EditorGUILayout.Foldout(_advanced, "추가 설정");
            if (_advanced)
            {
                options.clusterRadius = EditorGUILayout.FloatField("군집 반경 (m)", options.clusterRadius);
                options.supportTolerance = EditorGUILayout.FloatField("발판 높이 허용차 (m)", options.supportTolerance);
                options.attemptMultiplier = EditorGUILayout.IntSlider("자리 탐색 횟수 배율", options.attemptMultiplier, 10, 200);
            }
            if (EditorGUI.EndChangeCheck())
            {
                options.Clamp();
                CancelPreview();
                SaveSettings();
            }
            using (new EditorGUI.DisabledScope(!ValidScene))
            {
                bool nextPainting = GUILayout.Toggle(_painting, _painting ? "브러시 모드 켜짐" : "브러시 모드 시작", "Button");
                if (nextPainting != _painting) { EndStroke(); _painting = nextPainting; _engine = null; SceneView.RepaintAll(); }
                if (GUILayout.Button("선택한 플랫폼에 자동 배치 미리보기")) AutoPreview();
            }
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(_status, MessageType.Info);
            EditorGUILayout.LabelField($"미리보기 {Pending.Count()}개 · {_batches.Count}개 작업");
            EditorGUILayout.BeginHorizontal();
            using (new EditorGUI.DisabledScope(!ValidScene || !Pending.Any()))
                if (GUILayout.Button("배치 확정")) ConfirmPreview();
            if (GUILayout.Button("미리보기 취소")) { CancelPreview(); _status = "미리보기를 취소했습니다. 씬은 변경되지 않았습니다."; }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.HelpBox("브러시: Scene 뷰에서 좌클릭·드래그. Alt / 중간·오른쪽 버튼은 화면 조작입니다.\n"
                + "초록 상자는 배치될 프랍의 크기와 방향입니다. 확정 전까지 씬 오브젝트를 만들지 않습니다.\n"
                + "Esc: 미리보기 취소 및 브러시 종료. 확정 후 Ctrl+Z / Ctrl+Y로 드래그 한 번씩 되돌립니다.\n"
                + "크기는 프리팹 원래 크기에 곱합니다. 기존 풀은 약 4배 스케일을 기본으로 사용합니다.\n"
                + "씬 저장은 직접 실행하세요. 부모의 스케일이 균일한 구성을 권장합니다.", MessageType.None);
            EditorGUILayout.EndScrollView();
        }

        static LayerMask LayerField(string label, LayerMask mask)
        {
            var names = UnityEditorInternal.InternalEditorUtility.layers;
            int compact = 0;
            for (int i = 0; i < names.Length; i++) if ((mask.value & (1 << LayerMask.NameToLayer(names[i]))) != 0) compact |= 1 << i;
            compact = EditorGUILayout.MaskField(label, compact, names);
            int result = 0;
            for (int i = 0; i < names.Length; i++) if ((compact & (1 << i)) != 0) result |= 1 << LayerMask.NameToLayer(names[i]);
            return result;
        }

        private void HandleDrop(Rect rect)
        {
            var e = Event.current;
            if (!rect.Contains(e.mousePosition) || (e.type != EventType.DragUpdated && e.type != EventType.DragPerform)) return;
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (e.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                foreach (var prefab in DragAndDrop.objectReferences.OfType<GameObject>())
                    if (PrefabUtility.IsPartOfPrefabAsset(prefab) && options.prefabs.All(p => p.prefab != prefab))
                        options.prefabs.Add(new PropPrefabEntry { prefab = prefab });
                GUI.changed = true;
            }
            e.Use();
        }

        private void AddTutorialGrass()
        {
            const string folder = "Assets/Member/KYM/01.Graphics/Map_Assets/Smokey's Voxel Nature Pack/Prefabs/Grass/";
            foreach (var name in new[] { "Grass - Single", "Grass - Patch A", "Grass - Patch B" })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(folder + name + ".prefab");
                if (prefab != null && options.prefabs.All(p => p.prefab != prefab))
                    options.prefabs.Add(new PropPrefabEntry { prefab = prefab });
            }
            GUI.changed = true;
        }

        private PropPlacementEngine NewEngine(bool selectedOnly, int seed)
        {
            _scene = SceneManager.GetActiveScene();
            return new PropPlacementEngine(_scene, options, selectedOnly ? Selection.gameObjects : null, seed, Pending);
        }

        public void AutoPreview()
        {
            EndStroke();
            if (!Selection.gameObjects.Any(g => g.scene == SceneManager.GetActiveScene()))
            { _status = "씬의 플랫폼 또는 플랫폼이 들어 있는 부모를 선택하세요."; return; }
            try
            {
                _engine = NewEngine(true, options.seed);
                EditorUtility.DisplayProgressBar("프랍 배치", "메시 표면과 빈 공간을 검사하고 있습니다.", .3f);
                var batch = _engine.Generate(options.count, "프랍 자동 배치");
                _batches.Add(batch);
                _status = $"요청 {batch.Requested}개 중 {batch.Items.Count}개 배치 가능 · 표면 {_engine.SurfaceCount}개\n"
                    + (batch.Items.Count < batch.Requested ? "자리 또는 탐색 횟수가 부족합니다. 간격·크기·조건을 조절하세요.\n" : "")
                    + _engine.RejectionSummary;
            }
            catch (Exception ex) { _status = ex.Message; Debug.LogException(ex); }
            finally { EditorUtility.ClearProgressBar(); }
            _engine = null;
            SceneView.RepaintAll();
            Repaint();
        }

        public void BeginStroke(Vector3 point)
        {
            _engine = NewEngine(options.brushSelectedOnly, unchecked(options.seed + _strokeIndex++));
            _stroke = new PropPlacementBatch { Name = "프랍 브러시 드래그" };
            _batches.Add(_stroke);
            _lastPoint = point;
            Stamp(point);
        }

        public void ContinueStroke(Vector3 point)
        {
            if (_stroke == null) return;
            float distance = Vector3.Distance(_lastPoint, point);
            int steps = Mathf.Min(100, Mathf.FloorToInt(distance / options.strokeSpacing));
            if (steps == 0) return;
            Vector3 direction = (point - _lastPoint).normalized;
            for (int i = 0; i < steps; i++) { _lastPoint += direction * options.strokeSpacing; Stamp(_lastPoint); }
        }

        private void Stamp(Vector3 point)
        {
            if (_stroke.Items.Count >= 1000) return;
            int count = Mathf.Clamp(Mathf.RoundToInt(Mathf.PI * options.brushRadius * options.brushRadius * options.density), 1, 200);
            var batch = _engine.Generate(count, "브러시 도장", point);
            _stroke.Requested += count;
            _stroke.Items.AddRange(batch.Items);
            _status = $"이번 드래그: 요청 {_stroke.Requested}개 / 배치 가능 {_stroke.Items.Count}개\n{_engine.RejectionSummary}";
            Repaint();
        }

        public void EndStroke()
        {
            _stroke = null;
            _engine = null;
            if (_control != 0 && GUIUtility.hotControl == _control) GUIUtility.hotControl = 0;
            _control = 0;
        }

        public void ConfirmPreview()
        {
            EndStroke();
            if (!ValidScene || _scene != SceneManager.GetActiveScene()) { CancelPreview(); return; }
            if (outputParent != null && (EditorUtility.IsPersistent(outputParent) || outputParent.gameObject.scene != _scene))
            { _status = "생성할 부모는 현재 씬의 오브젝트여야 합니다."; return; }
            if (outputParent != null)
            {
                var scale = outputParent.lossyScale;
                if (scale.x <= 0 || Mathf.Abs(scale.x - scale.y) > .001f || Mathf.Abs(scale.x - scale.z) > .001f)
                { _status = "배치 크기가 변형되지 않도록 스케일이 양수이며 XYZ가 같은 부모를 지정하세요."; return; }
            }
            var check = new PropPlacementEngine(_scene, options, null, options.seed);
            if (Pending.Any(p => !check.Reserve(p)))
            {
                CancelPreview();
                _status = "미리보기 이후 표면 또는 주변 오브젝트가 바뀌었습니다. 미리보기를 다시 생성하세요.";
                return;
            }
            int count = 0;
            foreach (var batch in _batches) count += PropPlacementEngine.Commit(batch, _scene, outputParent).Count;
            CancelPreview();
            _status = $"{count}개 배치를 확정했습니다. 씬 저장은 직접 실행하세요.";
        }

        public void CancelPreview()
        {
            EndStroke();
            _batches.Clear();
            SceneView.RepaintAll();
        }

        private void DuringSceneGUI(SceneView view)
        {
            if (!ValidScene) return;
            if (_scene.IsValid() && _scene != SceneManager.GetActiveScene()) CancelPreview();
            var input = Event.current;
            if (input.type == EventType.KeyDown && input.keyCode == KeyCode.Escape && (_painting || _batches.Count > 0))
            { CancelPreview(); _painting = false; input.Use(); Repaint(); return; }
            if (input.type == EventType.Repaint)
            {
                Handles.color = new Color(.2f, 1f, .55f, .7f);
                foreach (var p in Pending)
                    using (new Handles.DrawingScope(Matrix4x4.TRS(p.Center, p.Rotation, Vector3.one)))
                        Handles.DrawWireCube(Vector3.zero, p.HalfSize * 2);
            }
            if (!_painting) return;
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (input.type == EventType.Layout && !input.alt) HandleUtility.AddDefaultControl(control);
            if (input.rawType == EventType.MouseUp && input.button == 0 && _stroke != null)
            { EndStroke(); input.Use(); return; }
            if (input.alt || input.button > 0) return;
            try
            {
                _engine ??= NewEngine(options.brushSelectedOnly, options.seed);
                if (!_engine.RaySurface(HandleUtility.GUIPointToWorldRay(input.mousePosition), out var hit)) return;
                if (input.type == EventType.Repaint)
                {
                    Handles.color = new Color(.25f, 1f, .55f, .12f);
                    Handles.DrawSolidDisc(hit.point, hit.normal, options.brushRadius);
                    Handles.color = Color.green;
                    Handles.DrawWireDisc(hit.point, hit.normal, options.brushRadius);
                }
                if (input.type == EventType.MouseDown && input.button == 0)
                { BeginStroke(hit.point); _control = control; GUIUtility.hotControl = control; input.Use(); }
                else if (input.type == EventType.MouseDrag && _stroke != null && GUIUtility.hotControl == _control)
                { ContinueStroke(hit.point); input.Use(); }
                if (input.type == EventType.MouseMove || input.type == EventType.MouseDrag) view.Repaint();
            }
            catch (Exception ex) { EndStroke(); _status = ex.Message; Repaint(); }
        }
    }
}
