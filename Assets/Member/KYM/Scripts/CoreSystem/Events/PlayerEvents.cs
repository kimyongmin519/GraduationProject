using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Item;
using EquipmentItemDataSO = Member.KDH._03.Scripts.Item.DataSO.EquipmentItemDataSO;
using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class PlayerEvents
    {
        public static readonly PickUpItemEvent PickUpItem = new();
        public static readonly PlayerItemAcquiredEvent ItemAcquired = new();
        public static readonly PlayerEquipItemEvent EquipItem = new();
    }

    public sealed class PlayerEquipItemEvent : GameEvent
    {
        public EquipmentItemDataSO ItemData { get; private set; }

        public PlayerEquipItemEvent InitData(EquipmentItemDataSO itemData)
        {
            ItemData = itemData;
            return this;
        }
    }

    public sealed class PickUpItemEvent : GameEvent
    {
        public ItemPickup PickableItem { get; private set; }

        public PickUpItemEvent InitData(ItemPickup pickableItem)
        {
            PickableItem = pickableItem;
            return this;
        }
    }

    public sealed class PlayerItemAcquiredEvent : GameEvent
    {
        public AbstractItemDataSO ItemData { get; private set; }
        public int Amount { get; private set; }

        public PlayerItemAcquiredEvent InitData(AbstractItemDataSO itemData, int amount)
        {
            ItemData = itemData;
            Amount = amount;
            return this;
        }
    }
}
