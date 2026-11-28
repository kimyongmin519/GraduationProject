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
        }

        private void HandlePickUpItemEvent(PickUpItemEvent evt)
        {
            ItemPickup target = evt.PickableItem;
            if (target == null || !target.CanPickUp) return;

            AbstractItemDataSO item = target.item;
            int amount = target.count;
            bool success = Inventory.CanAddItem(item, amount);
            if (success)
                Inventory.AddItem(item, amount);

            target.PickUpComplete(success);
            if (success)
                playerChannel.RaiseEvent(PlayerEvents.ItemAcquired.InitData(item, amount));
        }

        private void OnDestroy()
        {
            if (playerChannel != null)
                playerChannel.RemoveListener<PickUpItemEvent>(HandlePickUpItemEvent);
        }
    }
}
