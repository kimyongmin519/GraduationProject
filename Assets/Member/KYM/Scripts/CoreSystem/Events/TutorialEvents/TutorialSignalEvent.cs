using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;

namespace Member.KYM.Scripts.CoreSystem.Events.TutorialEvents
{
    public static class TutorialGameEvents
    {
        public static readonly TutorialSignalEvent Signal = new();
        public static readonly LocationReachedEvent LocationReached = new();
        public static readonly SetTutorialPathGuideEvent PathGuide = new();
    }

    public sealed class TutorialSignalEvent : GameEvent
    {
        public AssetNameSO Signal { get; private set; }
        
        public TutorialSignalEvent InitData(AssetNameSO signal)
        {
            Signal = signal;
            return this;
        }
    }
}
