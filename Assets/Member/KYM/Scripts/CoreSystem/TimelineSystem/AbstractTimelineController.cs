using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public abstract class AbstractTimelineController : MonoBehaviour
    {
        [SerializeField] protected TimelineManager timeline;
        [SerializeField] protected TimelineAsset introTimeline;
        [SerializeField, Min(1)] private int skipFramesBeforeEnd = 10;

        public UnityEvent OnIntroComplete;

        protected abstract bool OwnsPlayback { get; }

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
