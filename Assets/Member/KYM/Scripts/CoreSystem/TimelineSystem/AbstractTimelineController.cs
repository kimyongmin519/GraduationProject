using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public abstract class AbstractTimelineController : MonoBehaviour
    {
        [SerializeField] protected TimelineManager timeline;
        [SerializeField] protected TimelineAsset introTimeline;
        [Tooltip("스킵으로 이동할 시간(초). 0이면 타임라인 끝으로 이동합니다.")]
        [SerializeField, Min(0f)] private float skipTime;

        protected abstract bool OwnsPlayback { get; }

        protected virtual void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                SkipIntro();
        }

        public void SkipIntro()
        {
            if (!OwnsPlayback || !timeline.IsPlaying) return;
            timeline.SkipTo(skipTime > 0f ? skipTime : introTimeline.duration);
        }
    }
}
