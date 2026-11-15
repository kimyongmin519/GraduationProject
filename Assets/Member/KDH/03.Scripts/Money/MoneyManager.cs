using System;
using UnityEngine;

namespace Member.KDH._03.Scripts.Money
{
    
    [DefaultExecutionOrder(-100)]
    public class MoneyManager : MonoBehaviour
    {
        public static MoneyManager Instance;
        public static event Action<int> OnMoneyChanged;

        public int money = 100;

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

        public void Add(int amount)
        {
            money += amount;
            OnMoneyChanged?.Invoke(money);
        }

        public bool TrySpend(int amount)
        {
            if (money < amount)
                return false;

            money -= amount;
            OnMoneyChanged?.Invoke(money);
            return true;
        }
    }
}
