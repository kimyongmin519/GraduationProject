using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.CHJ.Scripts.UI.Inventory
{
    public static class InventoryEvents
    {
        public static readonly InventoryRequestEvent Request = new();
        public static readonly PreviewRequestEvent PreviewRequest = new();
        public static readonly HighlightRequestEvent HighlightRequest = new();
    }

    // 받는 쪽이 Provide로 답하고, 보낸 쪽은 바로 Model을 읽는다.
    public sealed class InventoryRequestEvent : GameEvent
    {
        public IInventoryModel Model { get; private set; }

        public InventoryRequestEvent InitData()
        {
            Model = null;
            return this;
        }

        public void Provide(IInventoryModel model) => Model = model;
    }

    public sealed class PreviewRequestEvent : GameEvent
    {
        public IPlayerPreview Preview { get; private set; }

        public PreviewRequestEvent InitData()
        {
            Preview = null;
            return this;
        }

        public void Provide(IPlayerPreview preview) => Preview = preview;
    }

    // 강조할 아이템이 없으면 Item은 null이다.
    public sealed class HighlightRequestEvent : GameEvent
    {
        public AbstractItemDataSO Item { get; private set; }

        public HighlightRequestEvent InitData()
        {
            Item = null;
            return this;
        }

        public void Provide(AbstractItemDataSO item) => Item = item;
    }
}
