using GGMLib.EventSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class BossDodgeGuideEvents
    {
        public static readonly SetBossDodgeGuideUIEvent SetUI = new();
    }

    public sealed class SetBossDodgeGuideUIEvent : GameEvent
    {
        public bool Visible { get; private set; }
        public string Message { get; private set; }

        public SetBossDodgeGuideUIEvent InitData(bool visible, string message)
        {
            Visible = visible;
            Message = message;
            return this;
        }
    }
}
