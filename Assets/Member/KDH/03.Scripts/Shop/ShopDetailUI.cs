using System;
using Member.KDH._03.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.Shop
{
    public class ShopDetailUI : MonoBehaviour
    {
        public event Action OnBuy;

        [SerializeField] private GameObject body;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text statText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private HoldButton buyButton;

        private void Awake()
        {
            buyButton.OnHoldComplete += () => OnBuy?.Invoke();
        }

        public void Show(ShopEntry entry)
        {
            body.SetActive(entry != null);
            messageText.text = "";
            if (entry == null)
                return;

            var item = entry.item;
            icon.sprite = item.icon;
            icon.enabled = item.icon != null;
            nameText.text = item.itemName;
            statText.text = ItemDetailUI.GetStatText(item);
            descriptionText.text = item.description;
            priceText.text = entry.price.ToString();
        }

        public void ShowMessage(string message)
        {
            messageText.text = message;
        }
    }
}
