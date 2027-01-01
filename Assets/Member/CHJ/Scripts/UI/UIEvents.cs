using GGMLib.EventSystem;

namespace Member.CHJ.Scripts.UI
{
    public static class UIEvents
    {
        public static readonly UIRegisterEvent Register = new();
        public static readonly UIUnregisterEvent Unregister = new();
        public static readonly UIOpenEvent Open = new();
        public static readonly UICloseEvent Close = new();
    }

    public sealed class UIRegisterEvent : GameEvent
    {
        public AbstractUI UI { get; private set; }

        public UIRegisterEvent InitData(AbstractUI ui)
        {
            UI = ui;
            return this;
        }
    }

    public sealed class UIUnregisterEvent : GameEvent
    {
        public AbstractUI UI { get; private set; }

        public UIUnregisterEvent InitData(AbstractUI ui)
        {
            UI = ui;
            return this;
        }
    }

    public sealed class UIOpenEvent : GameEvent
    {
        public UIType Type { get; private set; }

        public UIOpenEvent InitData(UIType type)
        {
            Type = type;
            return this;
        }
    }

    public sealed class UICloseEvent : GameEvent
    {
        public UIType Type { get; private set; }

        public UICloseEvent InitData(UIType type)
        {
            Type = type;
            return this;
        }
    }
}
