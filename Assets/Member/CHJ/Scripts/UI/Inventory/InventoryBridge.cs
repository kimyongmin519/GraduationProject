using System;
using System.Collections.Generic;
using System.Linq;
using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 화면과 인벤토리 데이터를 잇는다. 선택이나 탭 같은 화면 상태는 두지 않는다.
    public sealed class InventoryBridge : IDisposable
    {
        private readonly AbstractInventory _inventory;

        public event Action Changed;

        public IEnumerable<InventoryItem> Items =>
            _inventory.ItemDict.OrderBy(pair => pair.Key).Select(pair => pair.Value);

        public InventoryBridge(AbstractInventory inventory)
        {
            _inventory = inventory;
            _inventory.OnInventoryChanged += NotifyChanged;
        }

        public void Dispose() => _inventory.OnInventoryChanged -= NotifyChanged;

        private void NotifyChanged() => Changed?.Invoke();
    }
}
