using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 플레이어에 붙인다. 화면이 요청하면 인벤토리를 건넨다.
    public class InventoryProvider : MonoBehaviour, IModule
    {
        [SerializeField, Tooltip("InventoryUI와 같은 채널")] private GameEventChannelSO playerChannel;

        private AbstractInventory _inventory;

        public void Initialize(ModuleOwner owner)
        {
            _inventory = owner.GetModule<AbstractInventory>();
            playerChannel.AddListener<InventoryRequestEvent>(HandleRequest);
        }

        private void OnDestroy() => playerChannel.RemoveListener<InventoryRequestEvent>(HandleRequest);

        private void HandleRequest(InventoryRequestEvent evt) => evt.Provide(_inventory);
    }
}
