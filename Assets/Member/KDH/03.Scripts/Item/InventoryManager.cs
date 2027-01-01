using System;
using System.Collections.Generic;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.Item
{
    [DefaultExecutionOrder(-100)]
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance;

        public static event Action OnInventoryChanged;

        public List<InventoryItem> items = new List<InventoryItem>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            Instance = null;
            OnInventoryChanged = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }

        public void AddItem(AbstractItemDataSO itemData, int count = 1)
        {
            for (int i = 0; i < items.Count && count > 0; i++)
            {
                if (items[i].itemData != itemData)
                    continue;

                int space = itemData.maxStack - items[i].count;
                int add = Mathf.Min(space, count);
                items[i].count += add;
                count -= add;
            }

            while (count > 0)
            {
                int add = Mathf.Min(itemData.maxStack, count);
                items.Add(new InventoryItem(itemData, add));
                count -= add;
            }

            OnInventoryChanged?.Invoke();
        }

        public void RemoveItem(AbstractItemDataSO itemData, int count = 1)
        {
            for (int i = items.Count - 1; i >= 0 && count > 0; i--)
            {
                if (items[i].itemData != itemData)
                    continue;

                int take = Mathf.Min(items[i].count, count);
                items[i].count -= take;
                count -= take;

                if (items[i].count <= 0)
                    items.RemoveAt(i);
            }

            OnInventoryChanged?.Invoke();
        }

        public bool HasItem(AbstractItemDataSO itemData)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData == itemData)
                    return true;
            }

            return false;
        }

        public List<InventoryItem> GetItems<T>() where T : AbstractItemDataSO
        {
            List<InventoryItem> result = new List<InventoryItem>();

            foreach (InventoryItem item in items)
            {
                if (item.itemData is T)
                    result.Add(item);
            }

            return result;
        }
    }
}
