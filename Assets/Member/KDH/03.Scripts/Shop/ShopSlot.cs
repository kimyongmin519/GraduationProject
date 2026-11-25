using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.Shop
{
    public class ShopSlot : MonoBehaviour
    {
        public Image icon;
        public TMP_Text priceText;
        public Button button;
        public GameObject selectedFrame;

        private ShopEntry entry;
        private Action<ShopSlot> onClick;

        public ShopEntry Entry => entry;

        private void Awake()
        {
            button.onClick.AddListener(() => onClick?.Invoke(this));
        }

        public void Setup(ShopEntry newEntry, Action<ShopSlot> clickAction)
        {
            entry = newEntry;
            onClick = clickAction;
            icon.sprite = entry.item.icon;
            icon.enabled = entry.item.icon != null;
            priceText.text = entry.price.ToString();
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            selectedFrame.SetActive(selected);
        }
    }
}
