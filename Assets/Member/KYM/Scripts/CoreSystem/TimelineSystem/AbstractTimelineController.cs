using System;
using UnityEngine;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public abstract class AbstractTimelineController : MonoBehaviour, ISaveable
    {
        private bool _playbackCompleted;

        [SerializeField] protected TimelineManager timeline;
        [SerializeField] protected TimelineAsset introTimeline;
        [SerializeField] private bool playOnce;
        [SerializeField, Min(1)] private int skipFramesBeforeEnd = 10;

        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField, Min(0f)] private float fadeBeforePlayDuration = 0.5f;
        
        [field:Header("세이브 관련")]
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        private bool _isFadePending;
        private int _fadeRequestVersion;


        public UnityEvent OnTimelineComplete;

        protected abstract bool OwnsPlayback { get; }

        public string GetSaveData() => ShouldSkipPlayback().ToString();

        public void RestoreData(string data)
        {
            _playbackCompleted = bool.TryParse(data, out bool completed) && completed;
        }

        protected bool ShouldSkipPlayback() => playOnce && _playbackCompleted;

        protected void MarkPlaybackCompleted()
        {
            if (playOnce)
                _playbackCompleted = true;
        }

        protected void PlayAfterFade(Action onScreenCovered)
        {
            int version = ++_fadeRequestVersion;
            _isFadePending = true;
            uiChannel.RaiseEvent(SceneLoadEvents.FadeIn.InitData(fadeBeforePlayDuration, () =>
            {
                if (!_isFadePending || _fadeRequestVersion != version) return;

                _isFadePending = false;
                onScreenCovered();
            }));
        }

        /// <summary>
        /// 페이드 취소후 화면 복원을 말함
        /// </summary>
        protected bool CancelPendingFade()
        {
            if (!_isFadePending) return false;

            _isFadePending = false;
            _fadeRequestVersion++;
            RevealScreen();
            return true;
        }

        protected void RevealScreen() => uiChannel.RaiseEvent(SceneLoadEvents.FadeOut.InitData(fadeBeforePlayDuration));

        protected void RequestReturnFade() => uiChannel.RaiseEvent(SceneLoadEvents.TimelineReturnFade);

        protected virtual void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                SkipIntro();
        }

        public void SkipIntro()
        {
            if (!OwnsPlayback || !timeline.IsPlaying) return;
            double timeBeforeEnd = skipFramesBeforeEnd / introTimeline.editorSettings.frameRate;
            timeline.SkipTo(introTimeline.duration - timeBeforeEnd);
        }
    }
}
