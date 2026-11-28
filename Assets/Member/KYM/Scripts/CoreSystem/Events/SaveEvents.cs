using GGMLib.EventSystem;

using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class SaveEvents
    {
        public static readonly SavePrefEvent SavePref = new();
        public static readonly LoadPrefEvent LoadPref = new();
        public static readonly ResetProgressEvent ResetProgress = new();
        public static readonly SaveRestoreCompletedEvent RestoreCompleted = new();
    }
    
    public class SavePrefEvent : GameEvent { }
    public class LoadPrefEvent : GameEvent { }
    public sealed class SaveRestoreCompletedEvent : GameEvent { }

    public sealed class ResetProgressEvent : GameEvent
    {
        public SaveCategoryEnum Category { get; private set; }

        public ResetProgressEvent InitData(SaveCategoryEnum category)
        {
            Category = category;
            return this;
        }
    }
}
