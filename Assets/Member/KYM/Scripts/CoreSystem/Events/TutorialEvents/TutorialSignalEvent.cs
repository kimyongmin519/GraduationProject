using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;

namespace Member.KYM.Scripts.CoreSystem.Events.TutorialEvents
{
    public sealed class TutorialSignalEvent : GameEvent
    {
        public AssetNameSO Signal { get; }
        
        public  TutorialSignalEvent(AssetNameSO signal)
        {
            Signal = signal;
        }
    }
}