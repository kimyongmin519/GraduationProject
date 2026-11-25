using System.Collections.Generic;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Money;
using Member.KDH._03.Scripts.UI;
using Member.KYM.Scripts.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.Shop
{
    public class ShopUI : MonoBehaviour
    {
        public PlayerInputSO playerInput;
        public GameObject panel;
        public TMP_Text shopNameText;
        public TMP_Text shopDescriptionText;
        public Transform content;
        public ShopSlot slotPrefab;
        public Button closeButton;

        [Header("Detail")]
        public GameObject detailBody;
        public Image detailIcon;
        public TMP_Text nameText;
        public TMP_Text statText;
        public TMP_Text descriptionText;
        public TMP_Text buyPriceText;
        public TMP_Text messageText;
        public HoldButton buyButton;

        private Merchant merchant;
        private MoneyManager moneyManager;
        private ShopSlot selected;
        private List<ShopSlot> slots = new List<ShopSlot>();

        public static bool IsOpen { get; private set; }

        private void Awake()
        {
            panel.SetActive(false);
            closeButton.onClick.AddListener(Close);
            buyButton.OnHoldComplete += Buy;
        }

        private void OnEnable()
        {
            Merchant.OnShopOpened += Open;
        }

        private void OnDisable()
        {
            Merchant.OnShopOpened -= Open;
        }

        private void Update()
        {
            if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                Close();
        }

        private void Open(Merchant target)
        {
            if (IsOpen)
                return;

            merchant = target;
            if (moneyManager == null)
                moneyManager = FindFirstObjectByType<MoneyManager>();

            IsOpen = true;
            panel.SetActive(true);
            moneyManager.Add(0);
            playerInput.SetPlayerControl(false, false);
            if (merchant.stage != null)
                merchant.stage.Show();

            shopNameText.text = merchant.shop.shopName;
            shopDescriptionText.text = merchant.shop.shopDescription;
            messageText.text = "";
            MakeSlots();
            Select(slots.Count > 0 ? slots[0] : null);
        }

        private void Close()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            panel.SetActive(false);
            playerInput.SetPlayerControl(true);
            if (merchant != null && merchant.stage != null)
                merchant.stage.Hide();
        }

        private void MakeSlots()
        {
            List<ShopEntry> entries = merchant.shop.entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (i >= slots.Count)
                    slots.Add(Instantiate(slotPrefab, content));

                slots[i].gameObject.SetActive(true);
                slots[i].Setup(entries[i], Select);
            }

            for (int i = entries.Count; i < slots.Count; i++)
                slots[i].gameObject.SetActive(false);
        }

        private void Select(ShopSlot slot)
        {
            if (selected != null)
                selected.SetSelected(false);

            selected = slot;
            detailBody.SetActive(slot != null);
            if (slot == null)
                return;

            slot.SetSelected(true);
            var item = slot.Entry.item;
            detailIcon.sprite = item.icon;
            detailIcon.enabled = item.icon != null;
            nameText.text = item.itemName;
            statText.text = ItemDetailUI.GetStatText(item);
            descriptionText.text = item.description;
            buyPriceText.text = slot.Entry.price.ToString();
            messageText.text = "";
        }

        private void Buy()
        {
            if (selected == null)
                return;

            if (!moneyManager.TrySpend(selected.Entry.price))
            {
                messageText.text = "돈이 부족합니다";
                return;
            }

            InventoryManager.Instance.AddItem(selected.Entry.item);
            messageText.text = selected.Entry.item.itemName + " 구매 완료";
        }
    }
}
