using System;
using System.Collections.Generic;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.UI
{
    public class InventoryUI : MonoBehaviour
    {
        public Transform content;
        public GameObject slotPrefab;

        [Header("탭")]
        public Button allTab;
        public Button weaponTab;
        public Button armorTab;
        public Button artifactTab;

        private List<InventorySlot> slots = new List<InventorySlot>();
        private Func<List<InventoryItem>> currentTab;

        private void Awake()
        {
            allTab.onClick.AddListener(() => ChangeTab(() => InventoryManager.Instance.items));
            weaponTab.onClick.AddListener(() => ChangeTab(() => InventoryManager.Instance.GetItems<WeaponDataSO>()));
            armorTab.onClick.AddListener(() => ChangeTab(() => InventoryManager.Instance.GetItems<ArmorDataSO>()));
            artifactTab.onClick.AddListener(() => ChangeTab(() => InventoryManager.Instance.GetItems<ArtifactDataSO>()));

            currentTab = () => InventoryManager.Instance.items;
        }

        private void OnEnable()
        {
            InventoryManager.OnInventoryChanged += Refresh;
        }

        private void OnDisable()
        {
            InventoryManager.OnInventoryChanged -= Refresh;
        }

        private void Start()
        {
            Refresh();
        }

        private void ChangeTab(Func<List<InventoryItem>> tab)
        {
            currentTab = tab;
            Refresh();
        }

        private void Refresh()
        {
            List<InventoryItem> items = currentTab();

            for (int i = 0; i < items.Count; i++)
            {
                InventorySlot slot = GetSlot(i);
                slot.SetItem(items[i].itemData, items[i].count);
            }

            for (int i = items.Count; i < slots.Count; i++)
            {
                slots[i].gameObject.SetActive(false);
            }
        }

        private InventorySlot GetSlot(int index)
        {
            if (index < slots.Count)
            {
                slots[index].gameObject.SetActive(true);
                return slots[index];
            }

            InventorySlot newSlot = Instantiate(slotPrefab, content).GetComponent<InventorySlot>();
            slots.Add(newSlot);
            return newSlot;
        }
    }
}
