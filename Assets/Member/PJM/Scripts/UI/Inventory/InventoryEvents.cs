using GGMLib.EventSystem;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Inventory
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

}
