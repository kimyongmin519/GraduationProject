using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI.Inventory
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class InventorySlotView : AbstractUI, IDisposable, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text amount;
        [SerializeField] private Button button;
        [SerializeField] private GameObject highlight;
        private UnityAction _clicked;
        private int _slot = -1;
        private Action<InventorySlotView, bool> _hover;
        private bool _isHovered;

        public bool IsConfigured => icon != null && amount != null && button != null;
        public int Slot => _slot;

        private void Awake() => SetTargetActive(highlight, false);

        public void Initialize(Action<int> select, Action<InventorySlotView, bool> hover)
        {
            _hover = hover;
            _clicked = () => { if (_slot >= 0) select(_slot); };
            button.onClick.AddListener(_clicked);
        }

        public void Display(bool visible, InventorySlotData? data)
        {
            SetTargetActive(gameObject, visible);
            SetTargetActive(highlight, visible && data.HasValue && data.Value.IsTutorialSlot);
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
            _hover = null;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_slot < 0 || _isHovered) return;
            _isHovered = true;
            _hover?.Invoke(this, true);
        }

        public void OnPointerExit(PointerEventData eventData) => ClearHover();
        private void OnDisable() => ClearHover();

        private void ClearHover()
        {
            if (!_isHovered) return;
            _isHovered = false;
            _hover?.Invoke(this, false);
        }
    }
}
