using System;
using UnityEngine;

namespace Member.KDH._03.Scripts.Money
{
    public class MoneyManager : MonoBehaviour
    {
        public static MoneyManager Instance;
        public static event Action<int> OnMoneyChanged;

        public int money = 100;

        private int lastShownMoney = -1;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            if (money == lastShownMoney)
                return;

            lastShownMoney = money;
            OnMoneyChanged?.Invoke(money);
        }

        public void Add(int amount)
        {
            money += amount;
        }

        public bool TrySpend(int amount)
        {
            if (money < amount)
                return false;

            money -= amount;
            return true;
        }
    }
}
