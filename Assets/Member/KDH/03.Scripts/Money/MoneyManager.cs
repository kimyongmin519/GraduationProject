using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KDH._03.Scripts.Money
{
    
    [DefaultExecutionOrder(-100)]
    public class MoneyManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO systemChannel;
        public static event Action<int> OnMoneyChanged;

        public int money = 100;

        private void OnEnable()
        {
            systemChannel.AddListener<CollectCoinsEvent>(HandleCollected);
        }
        

        private void OnDisable()
        {
            systemChannel.RemoveListener<CollectCoinsEvent>(HandleCollected);
        }

        private void HandleCollected(CollectCoinsEvent evt)
        {
            Add(evt.Amount);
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
