using TMPro;
using UnityEngine;

namespace Member.KDH._03.Scripts.Money
{
    public class MoneyUI : MonoBehaviour
    {
        public TMP_Text amountText;

        private void OnEnable()
        {
            MoneyManager.OnMoneyChanged += Refresh;
            //Refresh(MoneyManager.Instance.money);
        }

        private void OnDisable()
        {
            MoneyManager.OnMoneyChanged -= Refresh;
        }

        private void Refresh(int money)
        {
            amountText.text = money.ToString();
        }
    }
}
