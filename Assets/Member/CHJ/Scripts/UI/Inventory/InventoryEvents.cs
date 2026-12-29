using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.CHJ.Scripts.UI.Inventory
{
    public static class InventoryEvents
    {
        public static readonly InventoryRequestEvent Request = new();
    }

    // 받는 쪽이 Provide로 답하고, 보낸 쪽은 바로 Inventory를 읽는다.
    public sealed class InventoryRequestEvent : GameEvent
    {
        public AbstractInventory Inventory { get; private set; }

        public InventoryRequestEvent InitData()
        {
            Inventory = null;
            return this;
        }

        public void Provide(AbstractInventory inventory) => Inventory = inventory;
    }
}
