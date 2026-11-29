using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Money;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    public class ShopBuyer
    {
        private MoneyManager moneyManager;

        public bool TryBuy(ShopEntry entry)
        {
            if (moneyManager == null)
                moneyManager = Object.FindFirstObjectByType<MoneyManager>();

            if (!moneyManager.TrySpend(entry.price))
                return false;

            InventoryManager.Instance.AddItem(entry.item);
            return true;
        }
    }
}
