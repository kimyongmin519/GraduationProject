using System;
using GGMLib.EventSystem;
using UnityEngine;
using UnityEngine.Rendering;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class PostProcessEvents
    {
        public static readonly PlayPostProcessEvent Play = new();
        public static readonly StopPostProcessEvent Stop = new();
    }

    public sealed class PlayPostProcessEvent : GameEvent
    {
        private static readonly AnimationCurve DefaultCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        public VolumeProfile Profile { get; private set; }
        public float Duration { get; private set; }
        public float Weight { get; private set; }
        public AnimationCurve Curve { get; private set; }
        public Guid PlaybackId { get; private set; }
        public int StepIndex { get; private set; }
        public double StartedAt { get; private set; }

        public PlayPostProcessEvent InitData(VolumeProfile profile, float duration, float weight = 1f,
            AnimationCurve curve = null, Guid playbackId = default, int stepIndex = 0, double startedAt = -1)
        {
            Profile = profile;
            Duration = duration;
            Weight = weight;
            Curve = curve ?? DefaultCurve;
            PlaybackId = playbackId == Guid.Empty ? Guid.NewGuid() : playbackId;
            StepIndex = stepIndex;
            StartedAt = startedAt < 0 ? Time.unscaledTimeAsDouble : startedAt;
            return this;
        }
    }

    public sealed class StopPostProcessEvent : GameEvent
    {
        public Guid PlaybackId { get; private set; }
        public int StepIndex { get; private set; }

        public StopPostProcessEvent InitData(Guid playbackId, int stepIndex = -1)
        {
            PlaybackId = playbackId;
            StepIndex = stepIndex;
            return this;
        }
    }
}
