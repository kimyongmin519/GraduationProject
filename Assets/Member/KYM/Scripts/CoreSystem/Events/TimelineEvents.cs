using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class TimelineEvents
    {
        public static readonly TimelineStartedEvent Started = new();
        public static readonly TimelineEndedEvent Ended = new();
        public static readonly TimelineSkipProgressEvent SkipProgress = new();
    }

    public sealed class TimelineStartedEvent : GameEvent
    {
        public bool StopBgm = true;

        public TimelineStartedEvent InitData(bool stopBgm)
        {
            StopBgm = stopBgm;
            return this;
        }
    }
    public sealed class TimelineEndedEvent : GameEvent { }

    public sealed class TimelineSkipProgressEvent : GameEvent
    {
        public TimelineManager Source;
        public bool Visible;
        public float Progress;

        public TimelineSkipProgressEvent InitData(TimelineManager source, bool visible, float progress)
        {
            Source = source;
            Visible = visible;
            Progress = progress;
            return this;
        }
    }
}
