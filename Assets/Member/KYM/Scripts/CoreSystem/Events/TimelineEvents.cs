using GGMLib.EventSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class TimelineEvents
    {
        public static readonly TimelineStartedEvent Started = new();
        public static readonly TimelineEndedEvent Ended = new();
    }

    public sealed class TimelineStartedEvent : GameEvent { }
    public sealed class TimelineEndedEvent : GameEvent { }
}
