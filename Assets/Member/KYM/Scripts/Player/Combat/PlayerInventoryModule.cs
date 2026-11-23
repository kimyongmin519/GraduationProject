using System.Collections.Generic;
using System.Linq;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat

{
    public class PlayerInventoryModule : AbstractInventory, IModule
    {
        [field: SerializeField] public int MaxInventorySize { get; private set; } = 30;
        
        private PlayerController _player;
        
        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            Debug.Assert(_player != null, $"{gameObject.name} is not attached to player");
            ItemDict = new Dictionary<int, InventoryItem>();
        }

        public override void AddItem(AbstractItemDataSO itemData, int count = 1)
        {
            IEnumerable<InventoryItem> items = GetItems(itemData);

            foreach (InventoryItem item in items)
            {
                if (count <= 0) break;
                if (item.IsFullStack) continue;

                count = item.AddStack(count);
            }
            
            if (count > 0)
                CreateNewInventoryItem(itemData, count);
            
            base.AddItem(itemData, count);
        }

        private void CreateNewInventoryItem(AbstractItemDataSO itemData, int count)
        {
            while (count > 0)
            {
                int slotNumber = FindEmptySlotNumber();
                int stackValue = count > itemData.maxStack ? itemData.maxStack : count;
                InventoryItem newItem = new InventoryItem(itemData, slotNumber, stackValue);
                count -= itemData.maxStack;
                ItemDict.Add(newItem.SlotNumber, newItem);
            }
        }

        private int FindEmptySlotNumber()
        {
            for (int i = 0; i < MaxInventorySize; i++)
            {
                if (!ItemDict.ContainsKey(i)) return i;
            }

            return -1;
        }

        public override void RemoveAt(int index, int count)
        {
            if (ItemDict.TryGetValue(index, out InventoryItem item))
            {
                int targetCount = Mathf.Min(item.StackSize, count);
                item.RemoveStack(targetCount);
                
                if(item.StackSize == 0) 
                    ItemDict.Remove(index);
            }
            base.RemoveAt(index, count);
        }

        public override bool CanAddItem(AbstractItemDataSO itemData, int count = 1)
        {
            int emptySlotCount = MaxInventorySize - ItemDict.Count;
            int emptyCapacity = itemData.maxStack * emptySlotCount;

            if (emptyCapacity > count)
                return true;

            int emptySize = GetItems(itemData)
                .Where(item => !item.IsFullStack)
                .Select(item => itemData.maxStack - item.StackSize).Sum();
            
            return emptySize + emptyCapacity >= count;
        }

    }
}