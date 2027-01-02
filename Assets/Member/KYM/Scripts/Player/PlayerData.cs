using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KDH._03.Scripts.Item;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerData : MonoBehaviour, IModule
    {
        [SerializeField] private GameEventChannelSO playerChannel;

        public GameEventChannelSO PlayerChannel => playerChannel;

        public PlayerInventoryModule Inventory { get; private set; }

        public void Initialize(ModuleOwner owner)
        {
            Debug.Assert(owner is PlayerController, "PlayerData는 플레이어 전용 모듈입니다.", this);
            Inventory = owner.GetModule<PlayerInventoryModule>();
            Debug.Assert(Inventory != null, "PlayerData에는 PlayerInventoryModule이 필요합니다.", this);
            playerChannel.AddListener<PickUpItemEvent>(HandlePickUpItemEvent);
            playerChannel.AddListener<AddItemEvent>(HandleAddItemEvent);
        }

        private void HandlePickUpItemEvent(PickUpItemEvent evt)
        {
            ItemPickup target = evt.PickableItem;
            if (target == null || !target.CanPickUp) return;

            AbstractItemDataSO item = target.item;
            int amount = target.count;
            bool success = TryAdd(item, amount);

            target.PickUpComplete(success);
            if (success)
                playerChannel.RaiseEvent(PlayerEvents.ItemAcquired.InitData(item, amount));
        }

        private void HandleAddItemEvent(AddItemEvent evt)
        {
            AbstractItemDataSO item = evt.ItemData;
            int amount = evt.Amount;
            bool success = TryAdd(item, amount);

            evt.SetResult(success);
            if (success)
                playerChannel.RaiseEvent(PlayerEvents.ItemAcquired.InitData(item, amount));
        }

        private bool TryAdd(AbstractItemDataSO item, int amount)
        {
            if (!Inventory.CanAddItem(item, amount)) return false;
            Inventory.AddItem(item, amount);
            return true;
        }

        private void OnDestroy()
        {
            if (playerChannel == null) return;
            playerChannel.RemoveListener<PickUpItemEvent>(HandlePickUpItemEvent);
            playerChannel.RemoveListener<AddItemEvent>(HandleAddItemEvent);
        }
    }
}
