using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI
{
    public sealed class InventorySlotView : AbstractUI, IDisposable
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text amount;
        [SerializeField] private Button button;
        private UnityAction _clicked;
        private int _slot = -1;

        public bool IsConfigured => icon != null && amount != null && button != null;

        public void Initialize(Action<int> select)
        {
            _clicked = () => { if (_slot >= 0) select(_slot); };
            button.onClick.AddListener(_clicked);
        }

        public void Display(bool visible, InventorySlotData? data)
        {
            SetTargetActive(gameObject, visible);
            if (!visible) return;
            _slot = data?.Slot ?? -1;
            icon.sprite = data?.Item != null ? data.Value.Item.ItemIcon : null;
            icon.enabled = icon.sprite != null;
            amount.text = data.HasValue && data.Value.Count > 1 ? data.Value.Count.ToString() : string.Empty;
            button.interactable = _slot >= 0;
        }

        public void Dispose()
        {
            if (button != null && _clicked != null) button.onClick.RemoveListener(_clicked);
            _clicked = null;
        }
    }
}
