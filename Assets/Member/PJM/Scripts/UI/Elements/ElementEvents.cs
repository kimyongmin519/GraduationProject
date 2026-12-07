using GGMLib.EventSystem;
using Member.PJM.Scripts.Actor;

namespace Member.PJM.Scripts.UI.Elements
{
    public sealed class ElementSelectionRequested : GameEvent
    {
        public ElementDataSO Element { get; }
        public ElementSelectionRequested(ElementDataSO element) => Element = element;
    }

    public sealed class ElementStateRequested : GameEvent { }

    public sealed class ElementStateChanged : GameEvent
    {
        public ElementDataSO Element { get; }
        public ElementStateChanged(ElementDataSO element) => Element = element;
    }
}
