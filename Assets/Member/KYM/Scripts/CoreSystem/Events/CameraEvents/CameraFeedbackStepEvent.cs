using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;

namespace Member.KYM.Scripts.CoreSystem.Events.CameraEvents
{
    public static class CameraFeedbackEvents
    {
        public static readonly PlayCameraFeedbackEvent Play = new();
        public static readonly StopCameraFeedbackEvent Stop = new();
        public static readonly CameraFeedbackStepStartedEvent StepStarted = new();
        public static readonly CameraFeedbackStepStoppedEvent StepStopped = new();
        public static readonly CameraImpulseEvent Impulse = new();
    }

    public sealed class CameraFeedbackStepStartedEvent : GameEvent
    {
        public CameraFeedbackRequestData Request { get; private set; }
        public int StepIndex { get; private set; }
        public CameraFeedbackStep Step { get; private set; }
        public double StartedAt { get; private set; } //해당 단계의 예정 시작 시간

        public CameraFeedbackStepStartedEvent InitData(CameraFeedbackRequestData request,
            int stepIndex, CameraFeedbackStep step, double startedAt)
        {
            Request = request;
            StepIndex = stepIndex;
            Step = step;
            StartedAt = startedAt;
            return this;
        }
    }

    public sealed class CameraFeedbackStepStoppedEvent : GameEvent
    {
        public Guid PlaybackId { get; private set; }
        public int StepIndex { get; private set; }

        public CameraFeedbackStepStoppedEvent InitData(Guid playbackId, int stepIndex)
        {
            PlaybackId = playbackId;
            StepIndex = stepIndex;
            return this;
        }
    }
}
