using System.Collections.Generic;
using GGMLib.EventSystem;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Inventory
{
    public sealed class InventoryStateChanged : GameEvent
    {
        public IReadOnlyList<InventorySlotData> Items { get; }
        public GameObject Owner { get; }
        public int Capacity { get; }
        public int SelectedSlot { get; }
        public bool IsOpen { get; }
        public bool CanEquip { get; }
        public bool IsEquipped { get; }
        public InventorySlotData? SelectedItem
        {
            get
            {
                foreach (var item in Items)
                    if (item.Slot == SelectedSlot) return item;
                return null;
            }
        }

        public InventoryStateChanged(GameObject owner, IReadOnlyList<InventorySlotData> items, int capacity,
            int selectedSlot, bool isOpen, bool canEquip, bool isEquipped)
        { Owner = owner; Items = items; Capacity = capacity; SelectedSlot = selectedSlot; IsOpen = isOpen; CanEquip = canEquip; IsEquipped = isEquipped; }
    }
}
