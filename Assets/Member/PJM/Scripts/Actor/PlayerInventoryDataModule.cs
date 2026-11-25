using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    public class PlayerInventoryDataModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private PlayerInventoryDataSO initialInventory;
        private PlayerInventoryModule _inventory;

        public PlayerInventoryDataSO InventoryData { get; private set; }

        public void Initialize(ModuleOwner owner)
        {
            _inventory = owner.GetModule<PlayerInventoryModule>();
            InventoryData = initialInventory != null
                ? Instantiate(initialInventory)
                : ScriptableObject.CreateInstance<PlayerInventoryDataSO>();
        }

        public void AfterInit()
        {
            if (_inventory == null)
            {
                Debug.LogError("PlayerInventoryModule is required.", this);
                return;
            }

            foreach (AbstractItemDataSO item in InventoryData.Items)
            {
                if (item != null && item.maxStack > 0 && _inventory.CanAddItem(item, 1))
                    _inventory.AddItem(item);
            }

            Synchronize();
            _inventory.OnInventoryChanged += Synchronize;
        }

        private void Synchronize()
        {
            var items = new List<AbstractItemDataSO>();
            foreach (InventoryItem slot in _inventory.ItemDict.Values)
            {
                for (int i = 0; i < slot.StackSize; i++)
                    items.Add(slot.ItemData);
            }
            InventoryData.ReplaceItems(items);
        }

        private void OnDestroy()
        {
            if (_inventory != null) _inventory.OnInventoryChanged -= Synchronize;
            if (InventoryData != null) Destroy(InventoryData);
        }
    }
}
