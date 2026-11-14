using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public abstract class AbstractTimelineController : MonoBehaviour
    {
        private static readonly HashSet<TimelineAsset> CompletedTimelines = new();

        [SerializeField] protected TimelineManager timeline;
        [SerializeField] protected TimelineAsset introTimeline;
        [SerializeField] private bool playOnce;
        [SerializeField, Min(1)] private int skipFramesBeforeEnd = 10;

        public UnityEvent OnIntroComplete;

        protected abstract bool OwnsPlayback { get; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCompletedTimelines() => CompletedTimelines.Clear();

        protected bool ShouldSkipPlayback() => playOnce && CompletedTimelines.Contains(introTimeline);

        protected void MarkPlaybackCompleted()
        {
            if (playOnce)
                CompletedTimelines.Add(introTimeline);
        }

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
