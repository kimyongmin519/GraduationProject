using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.ItemSystem
{
    public abstract class AbstractInventory : MonoBehaviour
    {
        public Dictionary<int, InventoryItem> ItemDict;

        public event Action OnInventoryChanged;

        protected void NotifyInventoryChanged() => OnInventoryChanged?.Invoke();

        public virtual InventoryItem GetItem(AbstractItemDataSO targetItem)
            => ItemDict.Values.FirstOrDefault(invenItem => invenItem.ItemData == targetItem);

        public virtual InventoryItem GetItem(int index) => ItemDict.GetValueOrDefault(index);


        public virtual IEnumerable<InventoryItem> GetItems(AbstractItemDataSO targetItem)
            => ItemDict.Values.Where(invenItem => invenItem.ItemData == targetItem);

        public virtual void AddItem(AbstractItemDataSO itemData, int count = 1)
        {
            NotifyInventoryChanged();
        }

        public virtual void RemoveAt(int index, int count)
        {
            NotifyInventoryChanged();
        }

        public abstract bool CanAddItem(AbstractItemDataSO itemData, int count);
    }
}
