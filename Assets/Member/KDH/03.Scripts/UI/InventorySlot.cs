using System;
using Member.KDH._03.Scripts.Item.DataSO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.UI
{
    public class InventorySlot : MonoBehaviour
    {
        public static event Action<AbstractItemDataSO> OnSlotClicked;

        public Image icon;
        public TMP_Text countText;
        public Button button;
        public Sprite emptyIcon;

        private AbstractItemDataSO item;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            OnSlotClicked = null;
        }

        private void Awake()
        {
            button.onClick.AddListener(Click);
        }

        public void SetItem(AbstractItemDataSO newItem, int count)
        {
            item = newItem;
            icon.sprite = item.icon;
            icon.color = Color.white;
            if (countText != null)
                countText.text = count > 1 ? "X" + count : "";
        }

        public void SetEmpty()
        {
            item = null;
            icon.sprite = emptyIcon;
            icon.color = emptyIcon != null ? new Color(1, 1, 1, 0.25f) : new Color(1, 1, 1, 0);

            if (countText != null)
                countText.text = "";
        }

        private void Click()
        {
            if (item != null)
                OnSlotClicked?.Invoke(item);
        }
    }
}
