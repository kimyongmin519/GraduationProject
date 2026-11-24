using System;
using GGMLib.EventSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public sealed class StopCameraFeedbackEvent : GameEvent
    {
        public Guid PlaybackId { get; private set; }

        public StopCameraFeedbackEvent InitData(Guid playbackId)
        {
            PlaybackId = playbackId;
            return this;
        }
    }
}
