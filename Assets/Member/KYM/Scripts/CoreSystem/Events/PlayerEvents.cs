using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Item;
using EquipmentItemDataSO = Member.KDH._03.Scripts.Item.DataSO.EquipmentItemDataSO;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Agents;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class PlayerEvents
    {
        public static readonly PickUpItemEvent PickUpItem = new();
        public static readonly AddItemEvent AddItem = new();
        public static readonly PlayerItemAcquiredEvent ItemAcquired = new();
        public static readonly PlayerEquipItemEvent EquipItem = new();
        public static readonly PlayerControlLockEvent SetControlLock = new();
        public static readonly PlayerLockOnChangedEvent LockOnChanged = new();
    }

    public sealed class PlayerLockOnChangedEvent : GameEvent
    {
        public Agent Target { get; private set; }

        public PlayerLockOnChangedEvent InitData(Agent target)
        {
            Target = target;
            return this;
        }
    }

    public sealed class PlayerControlLockEvent : GameEvent
    {
        public PlayerController Player { get; private set; }
        public bool Locked { get; private set; }

        public PlayerControlLockEvent InitData(PlayerController player, bool locked)
        {
            Player = player;
            Locked = locked;
            return this;
        }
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

    // 상점처럼 아이템을 바로 주는 곳에서 보낸다. 보낸 뒤 IsAdded로 들어갔는지 확인한다.
    public sealed class AddItemEvent : GameEvent
    {
        public AbstractItemDataSO ItemData { get; private set; }
        public int Amount { get; private set; }
        public bool IsAdded { get; private set; }

        public AddItemEvent InitData(AbstractItemDataSO itemData, int amount)
        {
            ItemData = itemData;
            Amount = amount;
            IsAdded = false;
            return this;
        }

        public void SetResult(bool isAdded) => IsAdded = isAdded;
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
