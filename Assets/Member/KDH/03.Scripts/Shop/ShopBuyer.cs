using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Money;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    public enum BuyResult
    {
        Success,
        NotEnoughMoney,
        InventoryFull
    }

    public class ShopBuyer
    {
        private readonly GameEventChannelSO playerChannel;
        private MoneyManager moneyManager;

        public ShopBuyer(GameEventChannelSO playerChannel)
        {
            this.playerChannel = playerChannel;
        }

        public BuyResult TryBuy(ShopEntry entry)
        {
            if (moneyManager == null)
                moneyManager = Object.FindFirstObjectByType<MoneyManager>();

            if (moneyManager.money < entry.price)
                return BuyResult.NotEnoughMoney;

            // 아이템이 들어간 뒤에 돈을 뺀다
            playerChannel.RaiseEvent(PlayerEvents.AddItem.InitData(entry.item, 1));
            if (!PlayerEvents.AddItem.IsAdded)
                return BuyResult.InventoryFull;

            moneyManager.TrySpend(entry.price);
            return BuyResult.Success;
        }
    }
}
