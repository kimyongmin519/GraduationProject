using System;
using UnityEngine;
using System.Collections.Generic;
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
        private static readonly HashSet<TimelineAsset> CompletedTimelines = new();

        [SerializeField] protected TimelineManager timeline;
        [SerializeField] protected TimelineAsset introTimeline;
        [SerializeField] private bool playOnce;
        [SerializeField, Min(1)] private int skipFramesBeforeEnd = 10;

        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField, Min(0f)] private float fadeBeforePlayDuration = 0.5f;
        
        [field:Header("세이브 관련")]
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [SerializeField] private GameEventChannelSO dataChannel;
        private FadeInEvent _pendingFade;


        public UnityEvent OnTimelineComplete;

        protected abstract bool OwnsPlayback { get; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetCompletedTimelines() => CompletedTimelines.Clear();

        public string GetSaveData() => ShouldSkipPlayback().ToString();

        public void RestoreData(string data)
        {
            if (playOnce && introTimeline != null && bool.TryParse(data, out bool completed) && completed)
                CompletedTimelines.Add(introTimeline);
        }

        protected bool ShouldSkipPlayback() => playOnce && CompletedTimelines.Contains(introTimeline);

        protected void MarkPlaybackCompleted()
        {
            if (playOnce && CompletedTimelines.Add(introTimeline) && SaveId != null)
                dataChannel?.RaiseEvent(SaveEvents.SavePref);
        }

        protected void PlayAfterFade(Action onScreenCovered)
        {
            FadeInEvent request = null;
            request = new FadeInEvent(fadeBeforePlayDuration, () =>
            {
                if (_pendingFade != request) return;

                _pendingFade = null;
                onScreenCovered();
            });
            _pendingFade = request;
            uiChannel.RaiseEvent(request);
        }

        /// <summary>
        /// 페이드 취소후 화면 복원을 말함
        /// </summary>
        protected bool CancelPendingFade()
        {
            if (_pendingFade == null) return false;

            _pendingFade = null;
            RevealScreen();
            return true;
        }

        protected void RevealScreen() => uiChannel.RaiseEvent(new FadeOutEvent(fadeBeforePlayDuration));

        protected void RequestReturnFade() => uiChannel.RaiseEvent(new TimelineReturnFadeRequestEvent());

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
