using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.SoundSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    public class AnimationSoundEditorWindow : EditorWindow
    {
        [SerializeField] private AnimationClip clip;
        [SerializeField] private GameObject previewModel;
        [SerializeField] private SoundClipSO defaultSound;
        [SerializeField] private List<AnimationSoundMarker> markers = new();
        [SerializeField] private float time;
        [SerializeField] private float playbackSpeed = 1f;
        [SerializeField] private bool loop = true;
        [SerializeField] private bool previewAudio = true;
        [SerializeField] private bool snapToFrames = true;
        [SerializeField] private bool dirty;
        [SerializeField] private int selected = -1;

        private AnimationSoundPreview _preview;
        private Vector2 _orbit = new(160f, 10f);
        private float _zoom = 1.2f;
        private Vector2 _scroll;
        private Vector2 _markerScroll;
        private string _error;
        private bool _playing;
        private double _lastUpdate;
        private int _dragMarker = -1;
        private int _dragUndoGroup;

        [MenuItem("Tools/KYM/애니메이션 사운드 편집기")]
        private static void Open()
        {
            var window = GetWindow<AnimationSoundEditorWindow>("애니메이션 사운드");
            window.minSize = new Vector2(700f, 650f);
            if (window.clip == null && Selection.activeObject is AnimationClip selectedClip)
                window.SelectClip(selectedClip);
        }

        private void OnEnable()
        {
            saveChangesMessage = "편집한 사운드 마커를 애니메이션에 저장할까요?";
            hasUnsavedChanges = dirty;
            if (!dirty && clip != null) markers = AnimationSoundEventUtility.Read(clip);
            Undo.undoRedoPerformed += HandleUndoRedo;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += HandlePlayMode;
            AssemblyReloadEvents.beforeAssemblyReload += ReleasePreview;
            RebuildPreview();
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= HandleUndoRedo;
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= HandlePlayMode;
            AssemblyReloadEvents.beforeAssemblyReload -= ReleasePreview;
            StopPlayback();
            ReleasePreview();
        }

        private void HandlePlayMode(PlayModeStateChange state)
        {
            StopPlayback();
            ReleasePreview();
            if (state == PlayModeStateChange.EnteredEditMode) RebuildPreview();
        }

        private void HandleUndoRedo()
        {
            StopPlayback();
            selected = Mathf.Clamp(selected, -1, markers.Count - 1);
            hasUnsavedChanges = dirty;
            RebuildPreview();
            Repaint();
        }

        private void OnGUI()
        {
            HandleKeyboard();
            using var disabled = new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode);
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawSelection();
            DrawPreview();
            if (clip != null)
            {
                DrawPlayback();
                DrawTimeline();
                DrawMarkers();
                DrawSelectedMarker();
                DrawSave();
            }
            if (!string.IsNullOrEmpty(_error)) EditorGUILayout.HelpBox(_error, MessageType.Warning);
            EditorGUILayout.EndScrollView();
        }

        private void DrawSelection()
        {
            AnimationClip nextClip = (AnimationClip)EditorGUILayout.ObjectField("애니메이션", clip, typeof(AnimationClip), false);
            if (nextClip != clip) SelectClip(nextClip);
            GameObject model = (GameObject)EditorGUILayout.ObjectField("미리보기 모델 · Animator 루트", previewModel, typeof(GameObject), true);
            if (model != previewModel)
            {
                previewModel = model;
                RebuildPreview();
            }
            defaultSound = (SoundClipSO)EditorGUILayout.ObjectField("새 마커의 사운드", defaultSound, typeof(SoundClipSO), false);
            EditorGUILayout.LabelField("인게임 재생: 실제 Agent의 Animator 오브젝트에 AnimationSoundModule과 SoundChannel이 필요합니다.", EditorStyles.miniLabel);
            if (clip != null && !AnimationSoundEventUtility.CanEdit(clip))
            {
                EditorGUILayout.HelpBox("첫 버전은 .anim 에셋을 편집합니다. FBX 내부 클립은 복사한 뒤 편집해 주세요.", MessageType.Info);
                if (GUILayout.Button("편집용 .anim 복사본 만들기")) DuplicateClip();
            }
        }

        private void DrawPreview()
        {
            Rect rect = GUILayoutUtility.GetRect(100f, Mathf.Clamp(position.height * 0.36f, 200f, 360f), GUILayout.ExpandWidth(true));
            GUI.Box(rect, GUIContent.none);
            if (_preview != null && Event.current.type == EventType.Repaint)
            {
                try { GUI.DrawTexture(rect, _preview.Draw(rect, _orbit, _zoom), ScaleMode.StretchToFill, false); }
                catch (Exception exception) { _error = "모델 미리보기: " + exception.Message; ReleasePreview(); }
            }
            else if (_preview == null)
                GUI.Label(rect, "미리보기 모델을 넣어 주세요. 원본 모델과 씬은 변경하지 않습니다.", EditorStyles.centeredGreyMiniLabel);

            Event evt = Event.current;
            if (rect.Contains(evt.mousePosition))
            {
                if (evt.type == EventType.MouseDrag && evt.button == 0 && GUIUtility.hotControl == 0)
                {
                    _orbit += new Vector2(evt.delta.x, -evt.delta.y) * 0.5f;
                    _orbit.y = Mathf.Clamp(_orbit.y, -85f, 85f);
                    evt.Use(); Repaint();
                }
                else if (evt.type == EventType.ScrollWheel)
                {
                    _zoom = Mathf.Clamp(_zoom * (1f + evt.delta.y * 0.06f), 0.25f, 5f);
                    evt.Use(); Repaint();
                }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("모델 화면 맞춤", GUILayout.Width(130f))) { _preview?.Frame(); _zoom = 1.2f; Repaint(); }
                if (GUILayout.Button("미리보기 새로고침", GUILayout.Width(140f))) RebuildPreview();
            }
        }

        private void DrawPlayback()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(clip.length <= 0f))
                {
                    if (GUILayout.Button(_playing ? "일시정지" : "재생", GUILayout.Width(85f))) TogglePlayback();
                }
                if (GUILayout.Button("처음으로", GUILayout.Width(80f))) { StopPlayback(); Seek(0f); }
                loop = GUILayout.Toggle(loop, "반복", GUILayout.Width(55f));
                previewAudio = GUILayout.Toggle(previewAudio, "소리", GUILayout.Width(55f));
                snapToFrames = GUILayout.Toggle(snapToFrames, "프레임 스냅", GUILayout.Width(100f));
                playbackSpeed = EditorGUILayout.Slider("속도", playbackSpeed, 0.1f, 3f);
            }
            EditorGUI.BeginChangeCheck();
            float next = EditorGUILayout.Slider("재생 위치", time, 0f, Mathf.Max(0f, clip.length));
            if (EditorGUI.EndChangeCheck()) { StopPlayback(); Seek(Snap(next)); }
            EditorGUILayout.LabelField($"{time:0.000}초 / {clip.length:0.000}초 · {Mathf.RoundToInt(time * clip.frameRate)} 프레임 / {clip.frameRate:0.##} fps");
            EditorGUILayout.LabelField("미리듣기는 SO의 볼륨·피치·랜덤 피치를 반영합니다. 3D 사운드는 거리 감쇠 없이 재생하며 믹서는 인게임에서 확인해 주세요.", EditorStyles.miniLabel);
            if (!AnimationSoundPreviewAudio.Supported)
                EditorGUILayout.HelpBox("현재 Unity 버전의 오디오 미리듣기 API를 찾지 못했습니다. 마커 편집과 저장은 가능합니다.", MessageType.Warning);
        }

        private void DrawTimeline()
        {
            Rect rect = GUILayoutUtility.GetRect(100f, 105f, GUILayout.ExpandWidth(true));
            int controlId = GUIUtility.GetControlID(FocusType.Passive, rect);
            EditorGUI.DrawRect(rect, new Color(0.13f, 0.14f, 0.16f));
            float width = Mathf.Max(1f, rect.width - 24f);
            float length = Mathf.Max(0.001f, clip.length);
            float X(float value) => rect.x + 12f + value / length * width;
            float At(float x) => Snap((x - rect.x - 12f) / width * length);
            for (int i = 0; i <= 10; i++)
            {
                float value = length * i / 10f;
                EditorGUI.DrawRect(new Rect(X(value), rect.y + 20f, 1f, 70f), new Color(1f, 1f, 1f, 0.08f));
                GUI.Label(new Rect(X(value) - 20f, rect.y, 55f, 20f), value.ToString("0.##"), EditorStyles.miniLabel);
            }
            Event evt = Event.current;
            for (int i = 0; i < markers.Count; i++)
            {
                Rect markerRect = new(X(markers[i].time) - 6f, rect.y + 27f + i % 3 * 14f, 12f, 22f);
                EditorGUI.DrawRect(markerRect, selected == i ? Color.yellow : new Color(0.2f, 0.8f, 1f));
                GUI.Label(markerRect, new GUIContent(string.Empty, markers[i].sound != null ? markers[i].sound.name : "사운드 미지정"));
                if (evt.type == EventType.MouseDown && evt.button == 0 && markerRect.Contains(evt.mousePosition))
                {
                    StopPlayback(); selected = i; Seek(markers[i].time);
                    if (AnimationSoundEventUtility.CanEdit(clip))
                    {
                        _dragMarker = i;
                        GUIUtility.hotControl = controlId;
                        Undo.IncrementCurrentGroup(); _dragUndoGroup = Undo.GetCurrentGroup();
                        Undo.RegisterCompleteObjectUndo(this, "사운드 마커 이동");
                    }
                    evt.Use(); Repaint();
                }
            }
            EditorGUI.DrawRect(new Rect(X(time), rect.y + 19f, 2f, 80f), Color.red);
            if (evt.type == EventType.MouseDrag && _dragMarker >= 0 && GUIUtility.hotControl == controlId)
            {
                markers[_dragMarker].time = At(evt.mousePosition.x);
                MarkDirty(); Seek(markers[_dragMarker].time); evt.Use(); Repaint();
            }
            else if (evt.type == EventType.MouseUp && _dragMarker >= 0)
            {
                Undo.CollapseUndoOperations(_dragUndoGroup); _dragMarker = -1; GUIUtility.hotControl = 0; evt.Use();
            }
            else if (evt.type == EventType.MouseDown && evt.button == 0 && rect.Contains(evt.mousePosition))
            {
                StopPlayback(); Seek(At(evt.mousePosition.x));
                if (evt.clickCount == 2 && AnimationSoundEventUtility.CanEdit(clip)) AddMarker(time, defaultSound);
                evt.Use(); Repaint();
            }
            if ((evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
                && rect.Contains(evt.mousePosition) && AnimationSoundEventUtility.CanEdit(clip))
            {
                SoundClipSO sound = DragAndDrop.objectReferences.OfType<SoundClipSO>().FirstOrDefault();
                if (sound != null)
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    if (evt.type == EventType.DragPerform) { DragAndDrop.AcceptDrag(); AddMarker(At(evt.mousePosition.x), sound); }
                    evt.Use();
                }
            }
        }

        private void DrawMarkers()
        {
            using (new EditorGUI.DisabledScope(!AnimationSoundEventUtility.CanEdit(clip)))
                if (GUILayout.Button("현재 위치에 사운드 추가")) AddMarker(time, defaultSound);
            _markerScroll = EditorGUILayout.BeginScrollView(_markerScroll, GUILayout.Height(Mathf.Clamp(markers.Count * 24f + 4f, 30f, 125f)));
            for (int i = 0; i < markers.Count; i++)
            {
                AnimationSoundMarker marker = markers[i];
                using var row = new EditorGUILayout.HorizontalScope();
                if (GUILayout.Button($"{i + 1}.  {marker.time:0.000}초 · {Mathf.RoundToInt(marker.time * clip.frameRate)}프레임", GUILayout.Width(240f)))
                { selected = i; StopPlayback(); Seek(marker.time); }
                GUILayout.Label(marker.sound != null ? marker.sound.name : "사운드 미지정");
                using (new EditorGUI.DisabledScope(marker.sound == null || !AnimationSoundPreviewAudio.Supported))
                    if (GUILayout.Button("듣기", GUILayout.Width(50f))) AnimationSoundPreviewAudio.Play(marker.sound);
                using (new EditorGUI.DisabledScope(!AnimationSoundEventUtility.CanEdit(clip)))
                {
                    if (GUILayout.Button("삭제", GUILayout.Width(50f))) { RemoveMarker(i); break; }
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawSelectedMarker()
        {
            if (selected < 0 || selected >= markers.Count) return;
            using var disabled = new EditorGUI.DisabledScope(!AnimationSoundEventUtility.CanEdit(clip));
            AnimationSoundMarker marker = markers[selected];
            EditorGUILayout.LabelField("선택한 사운드 마커", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            SoundClipSO sound = (SoundClipSO)EditorGUILayout.ObjectField("사운드 데이터", marker.sound, typeof(SoundClipSO), false);
            float seconds = EditorGUILayout.FloatField("시간 · 초", marker.time);
            int frames = EditorGUILayout.IntField("프레임", Mathf.RoundToInt(marker.time * clip.frameRate));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(this, "사운드 마커 수정");
                if (frames != Mathf.RoundToInt(marker.time * clip.frameRate)) seconds = frames / Mathf.Max(1f, clip.frameRate);
                marker.sound = sound; marker.time = Snap(seconds); MarkDirty(); Seek(marker.time);
            }
            if (marker.sound != null && (marker.sound.IsLooping || !marker.sound.HasClip))
                EditorGUILayout.HelpBox("AudioClip이 있고 Loop가 꺼진 사운드가 필요합니다.", MessageType.Warning);
        }

        private void DrawSave()
        {
            using var row = new EditorGUILayout.HorizontalScope();
            using (new EditorGUI.DisabledScope(!AnimationSoundEventUtility.CanEdit(clip)))
                if (GUILayout.Button(dirty ? "사운드 이벤트 저장 *" : "사운드 이벤트 저장")) SaveChanges();
            if (GUILayout.Button("클립에서 다시 읽기") && ConfirmChanges()) LoadMarkers();
        }

        private void AddMarker(float at, SoundClipSO sound)
        {
            Undo.RecordObject(this, "사운드 마커 추가");
            markers.Add(new AnimationSoundMarker { time = Snap(at), sound = sound });
            selected = markers.Count - 1; MarkDirty();
        }

        private void RemoveMarker(int index)
        {
            Undo.RecordObject(this, "사운드 마커 삭제");
            markers.RemoveAt(index); selected = Mathf.Min(index, markers.Count - 1); MarkDirty();
        }

        private void MarkDirty() { dirty = true; hasUnsavedChanges = true; }

        private float Snap(float value)
        {
            if (snapToFrames && clip.frameRate > 0f) value = Mathf.Round(value * clip.frameRate) / clip.frameRate;
            return Mathf.Clamp(value, 0f, clip.length);
        }

        private void Seek(float value)
        {
            time = Mathf.Clamp(value, 0f, clip.length);
            _preview?.Sample(time); Repaint();
        }

        private void TogglePlayback()
        {
            if (_playing) { StopPlayback(); return; }
            if (clip == null || clip.length <= 0f) return;
            if (previewAudio) AnimationSoundPreviewAudio.Prepare(markers.Select(marker => marker.sound));
            if (time >= clip.length) Seek(0f);
            _playing = true; _lastUpdate = EditorApplication.timeSinceStartup;
            PlayMarkers(time, time, true);
        }

        private void StopPlayback() { _playing = false; AnimationSoundPreviewAudio.Stop(); }

        private void Tick()
        {
            if (!_playing || clip == null || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (clip.length <= 0f) { StopPlayback(); return; }
            double now = EditorApplication.timeSinceStartup;
            float remaining = Mathf.Min(0.25f, (float)(now - _lastUpdate)) * playbackSpeed;
            _lastUpdate = now;
            while (remaining > 0f && _playing)
            {
                float end = Mathf.Min(clip.length, time + remaining);
                float consumed = end - time;
                PlayMarkers(time, end, false); time = end; remaining -= consumed;
                if (time < clip.length) break;
                if (!loop) { _playing = false; break; }
                if (previewAudio)
                {
                    AnimationSoundPreviewAudio.Prepare(markers.Select(marker => marker.sound));
                    _lastUpdate = EditorApplication.timeSinceStartup;
                }
                time = 0f; PlayMarkers(0f, 0f, true);
            }
            _preview?.Sample(time); Repaint();
        }

        private void PlayMarkers(float from, float to, bool includeStart)
        {
            if (!previewAudio) return;
            foreach (AnimationSoundMarker marker in markers.OrderBy(m => m.time))
                if ((marker.time > from || (includeStart && marker.time == from)) && marker.time <= to)
                    AnimationSoundPreviewAudio.Play(marker.sound);
        }

        private void HandleKeyboard()
        {
            Event evt = Event.current;
            if (evt.type != EventType.KeyDown || EditorGUIUtility.editingTextField || clip == null
                || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (evt.keyCode == KeyCode.Space) { TogglePlayback(); evt.Use(); }
            else if (evt.keyCode == KeyCode.Delete && selected >= 0 && selected < markers.Count && AnimationSoundEventUtility.CanEdit(clip))
            { RemoveMarker(selected); evt.Use(); }
        }

        private bool ConfirmChanges()
        {
            if (!dirty) return true;
            int choice = EditorUtility.DisplayDialogComplex("사운드 편집 내용", "현재 클립의 편집 내용을 저장할까요?", "저장", "취소", "버리기");
            return choice == 0 ? SaveClip() : choice == 2;
        }

        private void SelectClip(AnimationClip next)
        {
            if (!ConfirmChanges()) return;
            StopPlayback(); clip = next; time = 0f; selected = -1;
            LoadMarkers(); RebuildPreview();
        }

        private void LoadMarkers()
        {
            markers = clip != null ? AnimationSoundEventUtility.Read(clip) : new List<AnimationSoundMarker>();
            dirty = false; hasUnsavedChanges = false; selected = -1; _error = null; Repaint();
        }

        private void DuplicateClip()
        {
            string path = EditorUtility.SaveFilePanelInProject("편집용 애니메이션 저장", clip.name + " (Sound)", "anim", "원본을 유지하고 새 클립을 만듭니다.");
            if (string.IsNullOrEmpty(path)) return;
            path = AssetDatabase.GenerateUniqueAssetPath(path);
            AnimationClip copy = Instantiate(clip); copy.name = System.IO.Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(copy, path); AssetDatabase.SaveAssetIfDirty(copy); SelectClip(copy);
        }

        private bool SaveClip()
        {
            try
            {
                Undo.RecordObject(this, "사운드 편집 저장 상태");
                AnimationSoundEventUtility.Save(clip, markers);
                dirty = false; hasUnsavedChanges = false; _error = null; return true;
            }
            catch (Exception exception) { _error = exception.Message; return false; }
        }

        public override void SaveChanges() { if (SaveClip()) base.SaveChanges(); }
        public override void DiscardChanges() { LoadMarkers(); base.DiscardChanges(); }

        private void RebuildPreview()
        {
            ReleasePreview(); _error = null;
            if (clip == null || previewModel == null || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { _preview = new AnimationSoundPreview(previewModel, clip); _preview.Sample(time); }
            catch (Exception exception) { _error = "모델 미리보기: " + exception.Message; }
            Repaint();
        }

        private void ReleasePreview() { _preview?.Dispose(); _preview = null; AnimationSoundPreviewAudio.Dispose(); }
    }
}
