using System;
using Member.CHJ.Scripts.UI.Effects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.CHJ.Scripts.UI.Editor
{
    // 씬에 놓은 복사본에서 연출을 보여주고, 끝나면 원래 모습으로 되돌린다.
    public class UISequencePreview
    {
        private static UISequencePreview _current;

        private readonly UISequence _sequence;
        private readonly Action _onChanged;
        private GameObject _openedPanel;
        private double _startedAt;

        public bool IsShowing { get; private set; }
        public bool IsPlaying { get; private set; }
        public float CurrentTime { get; private set; }

        public UISequencePreview(UISequence sequence, Action onChanged)
        {
            _sequence = sequence;
            _onChanged = onChanged;
        }

        public void Play()
        {
            _startedAt = EditorApplication.timeSinceStartup;
            IsPlaying = true;
            EditorApplication.update += Tick;
            Show(0f);
        }

        public void Pause()
        {
            IsPlaying = false;
            EditorApplication.update -= Tick;
            _onChanged();
        }

        // time초일 때의 모습을 보여준다.
        public void Show(float time)
        {
            if (!IsShowing) Begin();
            CurrentTime = time;
            _sequence.Preview(time);
            // 보여준 값을 Unity가 프리팹에서 바꾼 값으로 기록하지 않게 한다.
            foreach (Component target in _sequence.Targets) EditorUtility.ClearDirty(target);
            EditorApplication.QueuePlayerLoopUpdate(); // Game 창을 다시 그린다
            _onChanged();
        }

        // 연출을 고쳤을 때, 보고 있던 순간을 새 값으로 다시 보여준다.
        public void Refresh()
        {
            if (IsShowing) _sequence.Restore();
            _sequence.Build();
            if (IsShowing)
            {
                _sequence.RememberOrigin();
                Show(Mathf.Min(CurrentTime, _sequence.Duration));
            }
            else _onChanged();
        }

        // 원래 모습으로 되돌린다.
        public void Stop()
        {
            if (!IsShowing) return;
            _current = null;
            IsShowing = false;
            CurrentTime = 0f;
            EditorSceneManager.sceneSaving -= HandleSaving;
            PrefabUtility.prefabInstanceApplying -= HandleApplying;
            EditorApplication.playModeStateChanged -= HandlePlayMode;

            _sequence.Restore();
            if (_openedPanel != null) _openedPanel.SetActive(false);
            _openedPanel = null;
            EditorApplication.QueuePlayerLoopUpdate();
            Pause();
        }

        private void Begin()
        {
            _current?.Stop(); // 한 번에 하나만 보여준다
            _current = this;
            IsShowing = true;
            // 미리보기 값이 씬이나 프리팹에 저장되지 않게 먼저 되돌린다.
            EditorSceneManager.sceneSaving += HandleSaving;
            PrefabUtility.prefabInstanceApplying += HandleApplying;
            EditorApplication.playModeStateChanged += HandlePlayMode;
            OpenPanel();
            _sequence.RememberOrigin();
        }

        // 꺼 둔 Panel은 보는 동안만 켠다.
        private void OpenPanel()
        {
            UIView view = _sequence.GetComponentInParent<UIView>(true);
            if (view == null) return;
            var panel = (GameObject)new SerializedObject(view).FindProperty("panel").objectReferenceValue;
            if (panel == null || panel.activeSelf) return;
            panel.SetActive(true);
            EditorUtility.ClearDirty(panel);
            _openedPanel = panel;
        }

        private void Tick()
        {
            if (_sequence == null) Stop(); // 재생 중에 복사본을 지웠을 때
            if (!IsPlaying) return; // 멈춘 프레임에 한 번 더 불릴 수 있다
            float time = (float)(EditorApplication.timeSinceStartup - _startedAt);
            Show(Mathf.Min(time, _sequence.Duration));
            if (time >= _sequence.Duration) Pause();
        }

        private void HandleSaving(Scene scene, string path) => Stop();
        private void HandleApplying(GameObject instance) => Stop();
        private void HandlePlayMode(PlayModeStateChange state) => Stop();
    }
}
