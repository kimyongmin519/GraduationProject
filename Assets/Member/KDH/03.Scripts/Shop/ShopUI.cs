using System.Collections;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Money;
using Member.KDH._03.Scripts.NpcTalk;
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
        public ShopSlot slotPrefab;

        [SerializeField] private GameEventChannelSO playerChannel;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text shopNameText;
        [SerializeField] private TMP_Text shopDescriptionText;
        [SerializeField] private Transform content;
        [SerializeField] private ShopDetailUI detail;
        [SerializeField] private Button closeButton;
        [SerializeField] private ScreenFader fader;
        [SerializeField] private float fadeTime = 0.3f;

        private Merchant merchant;
        private MoneyManager moneyManager;
        private ShopBuyer buyer;
        private ShopSlot selected;
        private List<ShopSlot> slots = new List<ShopSlot>();
        private bool isFading;

        public static bool IsOpen { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            IsOpen = false;
        }

        private void Awake()
        {
            buyer = new ShopBuyer(playerChannel);
            closeButton.onClick.AddListener(Close);
            panel.SetActive(false);
            detail.OnBuy += Buy;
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
            if (IsOpen || isFading)
                return;

            StartCoroutine(OpenRoutine(target));
        }

        private void Close()
        {
            if (!IsOpen || isFading)
                return;

            StartCoroutine(CloseRoutine());
        }

        private IEnumerator OpenRoutine(Merchant target)
        {
            isFading = true;
            playerInput.SetPlayerControl(false, false);
            yield return StartCoroutine(fader.Fade(1f, fadeTime));

            ShowShop(target);

            yield return StartCoroutine(fader.Fade(0f, fadeTime));
            isFading = false;
        }

        private IEnumerator CloseRoutine()
        {
            isFading = true;
            yield return StartCoroutine(fader.Fade(1f, fadeTime));

            HideShop();

            yield return StartCoroutine(fader.Fade(0f, fadeTime));
            playerInput.SetPlayerControl(true);
            isFading = false;
        }

        private void ShowShop(Merchant target)
        {
            merchant = target;
            if (moneyManager == null)
                moneyManager = FindFirstObjectByType<MoneyManager>();

            IsOpen = true;
            panel.SetActive(true);
            moneyManager.Add(0);
            if (merchant.stage != null)
                merchant.stage.Show();
            merchant.talkNpc.talkCamera.SetActive(false);

            shopNameText.text = merchant.shop.shopName;
            shopDescriptionText.text = merchant.shop.shopDescription;
            MakeSlots();
            Select(slots.Count > 0 ? slots[0] : null);
        }

        private void HideShop()
        {
            IsOpen = false;
            panel.SetActive(false);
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
            if (slot != null)
                slot.SetSelected(true);

            detail.Show(slot != null ? slot.Entry : null);
        }

        private void Buy()
        {
            if (selected == null)
                return;

            switch (buyer.TryBuy(selected.Entry))
            {
                case BuyResult.Success:
                    detail.ShowMessage(selected.Entry.item.itemName + " 구매 완료");
                    break;
                case BuyResult.NotEnoughMoney:
                    detail.ShowMessage("돈이 부족합니다");
                    break;
                case BuyResult.InventoryFull:
                    detail.ShowMessage("인벤토리가 가득 찼습니다");
                    break;
            }
        }
    }
}
