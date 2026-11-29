using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using UnityEngine;

namespace Member.PJM.Scripts.UI
{
    public enum InventoryAction { Open, Close, Select, Equip, Remove }

    public sealed class InventoryRequest : GameEvent
    {
        public InventoryAction Action { get; }
        public GameObject Owner { get; }
        public int Slot { get; }
        public int Count { get; }
        public InventoryRequest(GameObject owner, InventoryAction action, int slot = -1, int count = 0)
        { Owner = owner; Action = action; Slot = slot; Count = count; }
    }

    public readonly struct InventorySlotData
    {
        public int Slot { get; }
        public AbstractItemDataSO Item { get; }
        public int Count { get; }
        public InventorySlotData(int slot, AbstractItemDataSO item, int count)
        { Slot = slot; Item = item; Count = count; }
    }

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
