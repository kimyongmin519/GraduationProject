using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public class TimelineEventController : AbstractTimelineController
    {
        private bool _isPreparing;
        private bool _ownsPlayback;

        protected override bool OwnsPlayback => _ownsPlayback;

        private void OnEnable()
        {
            if (timeline == null) return;

            timeline.OnCompleted += HandleCompleted;
            timeline.OnCancelled += HandleCancelled;
        }

        protected override void OnDisable()
        {
            CancelTimeline();
            if (timeline == null) return;

            timeline.OnCompleted -= HandleCompleted;
            timeline.OnCancelled -= HandleCancelled;
            base.OnDisable();
        }

        public void PlayTimeline()
        {
            if (!enabled || timeline == null || introTimeline == null || timeline.IsPlaying
                || _isPreparing || _ownsPlayback || ShouldSkipPlayback())
                return;

            _isPreparing = true;
            PlayAfterFade(BeginPlayback);
        }

        public void CancelTimeline()
        {
            if (_isPreparing)
            {
                _isPreparing = false;
                CancelPendingFade();
            }
            else if (_ownsPlayback)
            {
                timeline.Cancel();
            }
        }

        private void BeginPlayback()
        {
            _isPreparing = false;
            if (timeline.IsPlaying)
            {
                RevealScreen();
                return;
            }

            _ownsPlayback = true;
            base.PlayTimeline();
        }

        private void HandleCompleted()
        {
            if (!_ownsPlayback) return;

            _ownsPlayback = false;
            MarkPlaybackCompleted();
            RequestReturnFade();
            OnTimelineComplete?.Invoke();
        }

        private void HandleCancelled()
        {
            if (!_ownsPlayback) return;

            _ownsPlayback = false;
            RevealScreen();
        }
    }
}
