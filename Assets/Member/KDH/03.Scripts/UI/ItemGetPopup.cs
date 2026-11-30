using System.Collections.Generic;
using Member.KDH._03.Scripts.Item;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.UI
{
    public class ItemGetPopup : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private float showTime = 3f;

        private Queue<AbstractItemDataSO> waitItems = new Queue<AbstractItemDataSO>();
        private float timer;
        private bool isShowing;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            ItemPickup.OnItemPicked += Add;
        }

        private void OnDisable()
        {
            ItemPickup.OnItemPicked -= Add;
        }

        private void Update()
        {
            if (!isShowing)
                return;

            timer -= Time.unscaledDeltaTime;

            bool pressed = Keyboard.current != null &&
                (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.fKey.wasPressedThisFrame);

            if (timer <= 0f || (pressed && timer < showTime - 0.2f))
                ShowNext();
        }

        private void Add(AbstractItemDataSO item)
        {
            waitItems.Enqueue(item);
            if (!isShowing)
                ShowNext();
        }

        private void ShowNext()
        {
            if (waitItems.Count == 0)
            {
                isShowing = false;
                panel.SetActive(false);
                return;
            }

            AbstractItemDataSO item = waitItems.Dequeue();
            icon.sprite = item.ItemIcon;
            nameText.text = string.IsNullOrEmpty(item.AssetName) ? item.name : item.AssetName;

            isShowing = true;
            timer = showTime;
            panel.SetActive(true);
        }
    }
}
