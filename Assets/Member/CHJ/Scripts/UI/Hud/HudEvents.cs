using GGMLib.EventSystem;

namespace Member.CHJ.Scripts.UI.Hud
{
    public static class HudEvents
    {
        public static readonly HudRequestEvent Request = new();
    }

    // 받는 쪽이 Provide로 답하고, 보낸 쪽은 바로 Model을 읽는다.
    public sealed class HudRequestEvent : GameEvent
    {
        public IHudModel Model { get; private set; }

        public HudRequestEvent InitData()
        {
            Model = null;
            return this;
        }

        public void Provide(IHudModel model) => Model = model;
    }
}
