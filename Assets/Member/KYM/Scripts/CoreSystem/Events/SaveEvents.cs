using GGMLib.EventSystem;

using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public class SaveEvents
    {
        public static readonly SavePrefEvent SavePref = new SavePrefEvent();
        public static readonly LoadPrefEvent LoadPref = new LoadPrefEvent();
    }
    
    public class SavePrefEvent : GameEvent { }
    public class LoadPrefEvent : GameEvent { }

    public sealed class ResetProgressEvent : GameEvent
    {
        public SaveCategoryEnum Category { get; }

        public ResetProgressEvent(SaveCategoryEnum category)
        {
            Category = category;
        }
    }
}
