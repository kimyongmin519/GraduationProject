using System;
using System.Collections.Generic;
using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 화면이 아는 인벤토리. 화면은 여기 있는 함수로만 내용을 바꾼다.
    public interface IInventoryModel
    {
        event Action Changed;
        IEnumerable<InventoryItem> Items { get; }

        bool IsEquipped(InventoryItem item);
        bool CanEquip(InventoryItem item);
        int GetRemovableCount(InventoryItem item);

        void ToggleEquip(InventoryItem item);
        void Remove(InventoryItem item, int count);
    }
}
