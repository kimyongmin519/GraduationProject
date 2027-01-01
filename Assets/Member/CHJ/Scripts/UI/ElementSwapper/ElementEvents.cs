using GGMLib.EventSystem;

namespace Member.CHJ.Scripts.UI.ElementSwapper
{
    public static class ElementEvents
    {
        public static readonly ElementRequestEvent Request = new();
    }

    // 받는 쪽이 Provide로 답하고, 보낸 쪽은 바로 Model을 읽는다.
    public sealed class ElementRequestEvent : GameEvent
    {
        public IElementModel Model { get; private set; }

        public ElementRequestEvent InitData()
        {
            Model = null;
            return this;
        }

        public void Provide(IElementModel model) => Model = model;
    }
}
