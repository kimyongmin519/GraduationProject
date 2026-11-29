using System.Collections.Generic;
using System.Linq;
using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat

{
    public class PlayerInventoryModule : AbstractInventory, IModule, ISaveable
    {
        [field: SerializeField] public int MaxInventorySize { get; private set; } = 30;
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [SerializeField] private ItemTableSO itemTable;

        [Serializable]
        private struct SlotSaveData
        {
            public int Slot;
            public string ItemKey;
            public int Count;
        }

        [Serializable]
        private struct InventorySaveData
        {
            public List<SlotSaveData> Items;
        }
        
        private PlayerController _player;
        
        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            Debug.Assert(_player != null, $"{gameObject.name} is not attached to player");
            ItemDict ??= new Dictionary<int, InventoryItem>();
        }

        public string GetSaveData()
        {
            var data = new InventorySaveData { Items = new List<SlotSaveData>() };
            if (ItemDict == null) return JsonUtility.ToJson(data);

            foreach (var pair in ItemDict.OrderBy(pair => pair.Key))
            {
                InventoryItem item = pair.Value;
                if (!itemTable.TryGetKey(item.ItemData, out string key))
                {
                    Debug.LogWarning($"아이템 테이블에 등록되지 않아 저장할 수 없습니다: {item.ItemData.name}", this);
                    continue;
                }

                data.Items.Add(new SlotSaveData { Slot = pair.Key, ItemKey = key, Count = item.StackSize });
            }

            return JsonUtility.ToJson(data);
        }

        public void RestoreData(string json)
        {
            InventorySaveData data = JsonUtility.FromJson<InventorySaveData>(json);
            if (data.Items == null) return;

            var restored = new Dictionary<int, InventoryItem>();
            foreach (SlotSaveData slot in data.Items)
            {
                AbstractItemDataSO item = itemTable.GetItem(slot.ItemKey);
                if (item == null)
                {
                    Debug.LogWarning($"저장된 아이템을 테이블에서 찾을 수 없습니다: {slot.ItemKey}", this);
                    continue;
                }
                if (slot.Slot < 0 || slot.Slot >= MaxInventorySize || slot.Count <= 0) continue;
                restored.TryAdd(slot.Slot, new InventoryItem(item, slot.Slot, slot.Count));
            }

            ItemDict = restored;
            NotifyInventoryChanged();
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
