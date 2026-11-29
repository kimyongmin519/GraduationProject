using System;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI.Inventory
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class InventoryQuantityUI : AbstractUI
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Slider quantity;
        [SerializeField] private TMP_Text quantityLabel, quantityTitle;
        [SerializeField] private Button apply;
        private int _pendingSlot = -1;
        private AbstractItemDataSO _pendingItem;
        private InventoryStateChanged _state;

        public event Action<int> OnConfirmed;
        public event Action OnClosed;
        public bool IsConfigured => panel != null && quantity != null && quantityLabel != null && quantityTitle != null && apply != null;

        private void Awake()
        {
            if (!IsConfigured) { Debug.LogError("인벤토리 수량 UI 참조가 연결되지 않았습니다.", this); enabled = false; return; }
            quantityTitle.text = "몇 개를 버릴까?";
            quantity.wholeNumbers = true;
            quantity.onValueChanged.AddListener(HandleQuantityChanged);
            apply.onClick.AddListener(Confirm);
            Close();
        }

        private void OnDestroy()
        {
            if (quantity != null) quantity.onValueChanged.RemoveListener(HandleQuantityChanged);
            if (apply != null) apply.onClick.RemoveListener(Confirm);
        }

        public void Show(InventorySlotData item, bool isEquipped)
        {
            int max = item.Count - (isEquipped ? 1 : 0);
            if (max <= 0) return;
            _pendingSlot = item.Slot;
            _pendingItem = item.Item;
            quantity.minValue = 1;
            quantity.maxValue = max;
            quantity.value = 1;
            HandleQuantityChanged(1);
            SetTargetActive(panel, true);
        }

        public void Reconcile(InventoryStateChanged state)
        {
            _state = state;
            if (!panel.activeSelf) return;
            var selected = state.SelectedItem;
            if (!selected.HasValue || selected.Value.Slot != _pendingSlot || selected.Value.Item != _pendingItem)
            { Close(); return; }
            int max = selected.Value.Count - (state.IsEquipped ? 1 : 0);
            if (max <= 0) Close();
            else quantity.maxValue = max;
        }

        public void Close()
        {
            if (panel == null || !panel.activeSelf) return;
            SetTargetActive(panel, false);
            OnClosed?.Invoke();
        }
        private void HandleQuantityChanged(float value) => quantityLabel.text = Mathf.RoundToInt(value).ToString();
        private void Confirm()
        {
            Close();
            var selected = _state?.SelectedItem;
            if (!selected.HasValue || selected.Value.Slot != _pendingSlot || selected.Value.Item != _pendingItem) return;
            OnConfirmed?.Invoke(Mathf.RoundToInt(quantity.value));
        }
    }
}
