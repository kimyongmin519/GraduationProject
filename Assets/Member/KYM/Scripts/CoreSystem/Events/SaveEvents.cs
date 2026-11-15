using GGMLib.EventSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public class SaveEvents
    {
        public static readonly SavePrefEvent SavePref = new SavePrefEvent();
        public static readonly LoadPrefEvent LoadPref = new LoadPrefEvent();
    }
    
    public class SavePrefEvent : GameEvent { }
    public class LoadPrefEvent : GameEvent { }
}