using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.PJM.Scripts.UI.Inventory
{
    public readonly struct InventorySlotData
    {
        public int Slot { get; }
        public AbstractItemDataSO Item { get; }
        public int Count { get; }
        public bool IsTutorialSlot { get; }

        public InventorySlotData(int slot, AbstractItemDataSO item, int count, bool isTutorialSlot = false)
        { Slot = slot; Item = item; Count = count; IsTutorialSlot = isTutorialSlot; }
    }
}
