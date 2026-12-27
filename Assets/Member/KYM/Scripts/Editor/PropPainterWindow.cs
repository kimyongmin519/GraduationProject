using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace Member.KYM.Scripts.Editor
{
    public sealed class PropPainterWindow : EditorWindow
    {
        private sealed class BrushStroke
        {
            public readonly PropPlacementBatch Batch = new() { Name = "프랍 브러시 드래그" };
            public readonly PropPlacementEngine Source;
            public readonly int Seed;
            public PropPlacementEngine Engine;

            public BrushStroke(PropPlacementEngine source, int seed)
            {
                Source = source;
                Seed = seed;
            }
        }

        private const double BrushBudgetMs = 4;
        private static readonly int BrushControlHint = "KymPropPainterBrush".GetHashCode();
        [SerializeField] private PropPlacementOptions options = new();
        [SerializeField] private Transform outputParent;
        private readonly List<PropPlacementBatch> _batches = new();
        private readonly Queue<(BrushStroke Stroke, Vector3 Point)> _brushStamps = new();
        private PropPlacementEngine _brushSource;
        private PropPlacementEngine _eraseSurface;
        private PropErasureEngine _eraser;
        private IEnumerator<PropPlacement> _brushSearch;
        private BrushStroke _stroke;
        private SceneView _strokeView;
        private Scene _scene;
        private Vector3 _lastPoint;
        private Vector2 _scroll;
        private int _control;
        private int _strokeIndex;
        private bool _painting;
        private string _status = "프리팹을 등록한 뒤 씬 뷰의 배치할 표면을 클릭하세요.";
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
            SceneView.beforeSceneGui += HandleSceneInput;
            SceneView.duringSceneGui += DrawScenePreview;
            Undo.undoRedoPerformed += HandleUndoRedo;
            EditorApplication.playModeStateChanged += HandlePlayMode;
            EditorApplication.hierarchyChanged += InvalidateBrushSource;
            ObjectChangeEvents.changesPublished += HandleObjectChanges;
        }

        private void OnDisable()
        {
            CancelPreview();
            SaveSettings();
            SceneView.beforeSceneGui -= HandleSceneInput;
            SceneView.duringSceneGui -= DrawScenePreview;
            Undo.undoRedoPerformed -= HandleUndoRedo;
            EditorApplication.playModeStateChanged -= HandlePlayMode;
            EditorApplication.hierarchyChanged -= InvalidateBrushSource;
            ObjectChangeEvents.changesPublished -= HandleObjectChanges;
        }

        private void HandlePlayMode(PlayModeStateChange state) { CancelPreview(); _painting = false; }
        private void HandleUndoRedo() { CancelPreview(); Repaint(); }
        private void InvalidateBrushSource() => _brushSource = null;
        private void HandleObjectChanges(ref ObjectChangeEventStream changes) => InvalidateBrushSource();
        private void OnSelectionChange() { if (options.brushSelectedOnly) InvalidateBrushSource(); Repaint(); }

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
            DrawBrushControls();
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
            options.overlapAllowance = EditorGUILayout.Slider(new GUIContent("프랍 겹침 허용",
                "0은 외곽이 닿는 거리, 1은 중심이 같은 배치까지 허용합니다. 최소 여유는 별도로 적용됩니다."),
                options.overlapAllowance, 0, 1);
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
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(options.eraseMode
                ? "목록에 등록한 프리팹의 위치가 브러시 반경 안에 들어오면 지우기 비율에 따라 즉시 지웁니다. 배치 비중이 0인 항목도 포함합니다.\n"
                    + "좌클릭·드래그로 지우고 Ctrl+Z / Ctrl+Y로 드래그 한 번씩 되돌리거나 다시 적용합니다. Esc는 브러시를 종료합니다."
                : "브러시는 씬 뷰에서 좌클릭하거나 드래그합니다. 초록 상자를 확인한 뒤 배치 확정을 누르세요.\n"
                + "Alt / 중간·오른쪽 버튼은 화면 조작, Esc는 미리보기 취소입니다. 확정 후 Ctrl+Z / Ctrl+Y는 드래그 단위로 적용됩니다.\n"
                + "크기는 프리팹 원래 크기에 곱합니다. 씬 저장은 직접 실행하세요.", MessageType.None);
            EditorGUILayout.EndScrollView();
        }

        private void DrawBrushControls()
        {
            using (new EditorGUI.DisabledScope(_brushStamps.Count > 0))
            {
                bool eraseMode = GUILayout.Toolbar(options.eraseMode ? 1 : 0, new[] { "배치", "지우기" }) == 1;
                if (eraseMode != options.eraseMode)
                {
                    EndStroke();
                    options.eraseMode = eraseMode;
                    _brushSource = null;
                    _status = eraseMode ? "등록된 프리팹을 좌클릭·드래그로 지웁니다. Ctrl+Z로 복구할 수 있습니다."
                        : "씬 뷰를 좌클릭·드래그해서 배치 미리보기를 만드세요.";
                    SaveSettings();
                    SceneView.RepaintAll();
                }
            }
            EditorGUI.BeginChangeCheck();
            if (options.eraseMode)
            {
                options.erasePercentage = EditorGUILayout.Slider(new GUIContent("지우기 비율 (%)",
                    "프랍마다 적용할 삭제 확률입니다. 같은 드래그에서는 프랍당 한 번 판정하며, 50%는 약 절반을 지웁니다."),
                    options.erasePercentage, 0, 100);
            }
            else
            {
                options.placementPercentage = EditorGUILayout.Slider(new GUIContent("배치 비율 (%)",
                    "밀도 또는 자동 배치 개수로 계산한 요청마다 한 번 적용할 배치 확률입니다. 50%는 약 절반을 선택합니다."),
                    options.placementPercentage, 0, 100);
            }
            if (EditorGUI.EndChangeCheck())
            {
                if (options.eraseMode) EndStroke();
                else CancelPreview();
                SaveSettings();
            }
            using (new EditorGUI.DisabledScope(!ValidScene))
            {
                string brushName = options.eraseMode ? "지우기 브러시" : "배치 브러시";
                bool nextPainting = GUILayout.Toggle(_painting, _painting ? brushName + " 켜짐" : brushName + " 시작", "Button");
                if (nextPainting != _painting) { EndStroke(); _painting = nextPainting; _brushSource = null; SceneView.RepaintAll(); }
                using (new EditorGUI.DisabledScope(_brushStamps.Count > 0))
                    if (GUILayout.Button("선택한 플랫폼에 자동 배치 미리보기")) AutoPreview();
            }
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(_status, MessageType.Info);
            string progress = _brushStamps.Count > 0 ? $" · 브러시 {_brushStamps.Count}곳 계산 중" : "";
            EditorGUILayout.LabelField($"미리보기 {Pending.Count()}개 · {_batches.Count}개 작업{progress}");
            EditorGUILayout.BeginHorizontal();
            using (new EditorGUI.DisabledScope(!ValidScene || _brushStamps.Count > 0 || !Pending.Any()))
                if (GUILayout.Button("배치 확정")) ConfirmPreview();
            if (GUILayout.Button("미리보기 취소")) { CancelPreview(); _status = "미리보기를 취소했습니다."; }
            EditorGUILayout.EndHorizontal();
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

        private PropPlacementEngine NewEngine(bool selectedOnly, int seed, IEnumerable<PropPlacement> pending = null)
        {
            _scene = SceneManager.GetActiveScene();
            return new PropPlacementEngine(_scene, options, selectedOnly ? Selection.gameObjects : null, seed, pending);
        }

        public void AutoPreview()
        {
            if (_brushStamps.Count > 0) return;
            EndStroke();
            if (!Selection.gameObjects.Any(g => g.scene == SceneManager.GetActiveScene()))
            { _status = "씬의 플랫폼 또는 플랫폼이 들어 있는 부모를 선택하세요."; return; }
            try
            {
                var engine = NewEngine(true, options.seed, Pending);
                EditorUtility.DisplayProgressBar("프랍 배치", "메시 표면과 빈 공간을 검사하고 있습니다.", .3f);
                var batch = engine.Generate(options.count, "프랍 자동 배치");
                _batches.Add(batch);
                _status = $"요청 {batch.Requested}개 중 {batch.Items.Count}개 배치 가능 · 비율 {options.placementPercentage:0.#}% · 표면 {engine.SurfaceCount}개\n"
                    + (batch.Items.Count < batch.Requested ? "배치 비율과 표면·간격·장애물 조건에 따라 개수가 줄어들 수 있습니다.\n" : "")
                    + engine.RejectionSummary;
            }
            catch (Exception ex) { _status = ex.Message; Debug.LogException(ex); }
            finally { EditorUtility.ClearProgressBar(); }
            SceneView.RepaintAll();
            Repaint();
        }

        public void BeginStroke(Vector3 point)
        {
            _brushSource ??= NewEngine(options.brushSelectedOnly, options.seed);
            if (options.eraseMode)
            {
                _eraseSurface = _brushSource;
                _eraser = new PropErasureEngine(_scene, options.prefabs, options.erasePercentage,
                    unchecked(options.seed + _strokeIndex++));
                _lastPoint = point;
                EraseTo(point);
                return;
            }
            _stroke = new BrushStroke(_brushSource, unchecked(options.seed + _strokeIndex++));
            _batches.Add(_stroke.Batch);
            _lastPoint = point;
            EnqueueStamp(point);
            _status = "배치 위치를 검사하고 있습니다.";
            Repaint();
        }

        public void ContinueStroke(Vector3 point)
        {
            if (_eraser != null) { EraseTo(point); return; }
            if (_stroke == null) return;
            float distance = Vector3.Distance(_lastPoint, point);
            int steps = Mathf.Min(100, Mathf.FloorToInt(distance / options.strokeSpacing));
            if (steps == 0) return;
            Vector3 direction = (point - _lastPoint).normalized;
            for (int i = 0; i < steps; i++) { _lastPoint += direction * options.strokeSpacing; EnqueueStamp(_lastPoint); }
        }

        private void EraseTo(Vector3 point)
        {
            _eraser.Erase(_lastPoint, point, options.brushRadius);
            _lastPoint = point;
            _brushSource = null;
            _status = $"이번 드래그: {_eraser.ErasedCount}개 지움 · 비율 {options.erasePercentage:0.#}% · Ctrl+Z로 복구";
            SceneView.RepaintAll();
            Repaint();
        }

        private void EnqueueStamp(Vector3 point)
        {
            if (_stroke.Batch.Items.Count >= 1000) return;
            if (_brushStamps.Count == 0) EditorApplication.update += ProcessBrushStamps;
            _brushStamps.Enqueue((_stroke, point));
        }

        private void ProcessBrushStamps()
        {
            if (!ValidScene || _scene != SceneManager.GetActiveScene())
            {
                CancelPreview();
                Repaint();
                return;
            }

            long deadline = Stopwatch.GetTimestamp() + (long)(Stopwatch.Frequency * BrushBudgetMs / 1000);
            BrushStroke processed = null;
            bool previewChanged = false;
            try
            {
                while (_brushStamps.Count > 0 && Stopwatch.GetTimestamp() < deadline)
                {
                    var (stroke, point) = _brushStamps.Peek();
                    if (_brushSearch == null)
                    {
                        if (stroke.Batch.Items.Count >= 1000) { _brushStamps.Dequeue(); continue; }
                        stroke.Engine ??= new PropPlacementEngine(stroke.Source, stroke.Seed, Pending);
                        int count = Mathf.Clamp(Mathf.RoundToInt(Mathf.PI * options.brushRadius * options.brushRadius * options.density), 1, 200);
                        stroke.Batch.Requested += count;
                        _brushSearch = stroke.Engine.Search(count, point).GetEnumerator();
                        if (Stopwatch.GetTimestamp() >= deadline) break;
                    }
                    processed = stroke;
                    if (!_brushSearch.MoveNext())
                    {
                        _brushSearch.Dispose();
                        _brushSearch = null;
                        _brushStamps.Dequeue();
                    }
                    else if (_brushSearch.Current is PropPlacement placement)
                    {
                        stroke.Batch.Items.Add(placement);
                        previewChanged = true;
                    }
                }
                if (processed != null)
                    _status = $"이번 드래그: 요청 {processed.Batch.Requested}개 / 배치 가능 {processed.Batch.Items.Count}개 · 비율 {options.placementPercentage:0.#}%\n{processed.Engine.RejectionSummary}";
            }
            catch (Exception ex)
            {
                EndStroke();
                ClearBrushStamps();
                _brushSource = null;
                _status = ex.Message;
            }
            if (_brushStamps.Count == 0) EditorApplication.update -= ProcessBrushStamps;
            if (previewChanged) SceneView.RepaintAll();
            Repaint();
        }

        private void ClearBrushStamps()
        {
            EditorApplication.update -= ProcessBrushStamps;
            _brushSearch?.Dispose();
            _brushSearch = null;
            _brushStamps.Clear();
        }

        public void EndStroke()
        {
            _eraser?.EndStroke();
            _eraser = null;
            _eraseSurface = null;
            _stroke = null;
            _strokeView = null;
            if (_control != 0 && GUIUtility.hotControl == _control) GUIUtility.hotControl = 0;
            _control = 0;
        }

        public void ConfirmPreview()
        {
            if (_brushStamps.Count > 0) return;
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
            ClearBrushStamps();
            _brushSource = null;
            _scene = default;
            _batches.Clear();
            SceneView.RepaintAll();
        }

        private void HandleSceneInput(SceneView view)
        {
            if (!ValidScene) return;
            if (_scene.IsValid() && _scene != SceneManager.GetActiveScene()) CancelPreview();
            var input = Event.current;
            if (input.type == EventType.KeyDown && input.keyCode == KeyCode.Escape && (_painting || _batches.Count > 0))
            { CancelPreview(); _painting = false; input.Use(); Repaint(); return; }
            if (!_painting || (_strokeView != null && _strokeView != view)) return;

            int control = GUIUtility.GetControlID(BrushControlHint, FocusType.Passive);
            if (input.type == EventType.MouseMove) { view.Repaint(); return; }
            if (input.rawType == EventType.MouseUp && input.button == 0 && _strokeView == view)
            { EndStroke(); if (input.type != EventType.Used) input.Use(); return; }
            if (input.alt || input.button != 0) return;
            bool start = input.type == EventType.MouseDown && _stroke == null && _eraser == null && GUIUtility.hotControl == 0;
            bool drag = input.type == EventType.MouseDrag && _strokeView == view && GUIUtility.hotControl == _control;
            if (!start && !drag) return;

            // 선택 도구가 입력을 처리하기 전에 브러시가 좌클릭을 받는다.
            Ray ray = HandleUtility.GUIPointToWorldRay(input.mousePosition);
            input.Use();
            try
            {
                var source = _eraseSurface ?? _stroke?.Source ?? GetBrushSource();
                if (start && !options.eraseMode && !source.HasPrefabs)
                { _status = "배치할 프리팹을 등록하고 비중을 0보다 크게 설정하세요."; Repaint(); return; }
                if (!source.RaySurface(ray, out var hit))
                {
                    if (start) { _status = "커서 아래에 배치할 표면이 없습니다. 배치 표면 레이어를 확인하세요."; Repaint(); }
                    return;
                }
                if (start)
                {
                    BeginStroke(hit.point);
                    _strokeView = view;
                    _control = control;
                    GUIUtility.hotControl = control;
                }
                else ContinueStroke(hit.point);
                view.Repaint();
            }
            catch (Exception ex) { EndStroke(); ClearBrushStamps(); _brushSource = null; _status = ex.Message; Repaint(); }
        }

        private PropPlacementEngine GetBrushSource() => _brushSource ??= NewEngine(options.brushSelectedOnly, options.seed);

        private void DrawScenePreview(SceneView view)
        {
            if (!ValidScene || Event.current.type != EventType.Repaint) return;
            Handles.color = new Color(.2f, 1f, .55f, .7f);
            foreach (var p in Pending)
                using (new Handles.DrawingScope(Matrix4x4.TRS(p.Center, p.Rotation, Vector3.one)))
                    Handles.DrawWireCube(Vector3.zero, p.HalfSize * 2);
            if (!_painting || Event.current.alt) return;

            try
            {
                var source = _eraseSurface ?? _stroke?.Source ?? GetBrushSource();
                if (!source.RaySurface(HandleUtility.GUIPointToWorldRay(Event.current.mousePosition), out var hit)) return;
                Handles.color = options.eraseMode ? new Color(1f, .25f, .2f, .12f) : new Color(.25f, 1f, .55f, .12f);
                Handles.DrawSolidDisc(hit.point, hit.normal, options.brushRadius);
                Handles.color = options.eraseMode ? Color.red : Color.green;
                Handles.DrawWireDisc(hit.point, hit.normal, options.brushRadius);
            }
            catch (Exception ex) { _status = ex.Message; Repaint(); }
        }
    }
}
