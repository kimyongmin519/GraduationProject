using System;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;
using ConsumableItemDataSO = Member.KDH._03.Scripts.Item.DataSO.ConsumableItemDataSO;

namespace Member.PJM.Scripts.UI.Inventory
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class InventoryPreviewUI : AbstractUI
    {
        [SerializeField] private Image previewIcon;
        [SerializeField] private GameObject previewPanel;
        [SerializeField] private TMP_Text previewName, previewDescription;
        [SerializeField] private GameObject interactHint, actions;
        [SerializeField] private Button equip, remove, consume;
        [SerializeField] private TMP_Text equipLabel;

        private InventoryStateChanged _state;
        public event Action OnEquipRequested;
        public event Action<InventorySlotData, bool> OnRemoveRequested;
        public event Action<bool> VisibilityChanged;

        public bool IsVisible => isActiveAndEnabled && previewPanel != null && previewPanel.activeInHierarchy;

        public bool IsConfigured => previewPanel != null && previewIcon != null && previewName != null && previewDescription != null &&
            interactHint != null && actions != null && equip != null && remove != null && consume != null && equipLabel != null;

        private void Awake()
        {
            if (!IsConfigured) { Debug.LogError("인벤토리 프리뷰 참조가 연결되지 않았습니다.", this); enabled = false; return; }
            equip.onClick.AddListener(HandleEquip);
            remove.onClick.AddListener(HandleRemove);
            SetTargetActive(interactHint, false);
            SetVisible(false);
        }

        private void OnDestroy()
        {
            if (equip != null) equip.onClick.RemoveListener(HandleEquip);
            if (remove != null) remove.onClick.RemoveListener(HandleRemove);
        }

        private void OnEnable() => VisibilityChanged?.Invoke(IsVisible);

        private void OnDisable() => VisibilityChanged?.Invoke(false);

        public void Display(InventoryStateChanged state)
        {
            _state = state;
            var selected = state.SelectedItem;
            AbstractItemDataSO item = selected?.Item;
            previewIcon.sprite = item != null ? item.ItemIcon : null;
            previewIcon.enabled = previewIcon.sprite != null;
            previewName.text = item != null ? (string.IsNullOrEmpty(item.AssetName) ? item.name : item.AssetName) : string.Empty;
            string stats = item switch
            {
                WeaponDataSO weapon => $"공격력 {weapon.BaseDamage:0.##}",
                ArmorDataSO armor => $"방어력 {armor.defense}",
                ConsumableItemDataSO consumable => $"회복량 {consumable.healAmount}",
                _ => string.Empty
            };
            string description = item != null ? item.GetDescription() : string.Empty;
            previewDescription.text = string.IsNullOrWhiteSpace(stats) ? description ?? string.Empty :
                string.IsNullOrWhiteSpace(description) ? stats : $"{stats}\n\n{description}";
            SetTargetActive(interactHint, item != null && IsVisible);
            SetTargetActive(equip.gameObject, item is WeaponDataSO);
            equip.interactable = state.CanEquip;
            equipLabel.text = state.IsEquipped ? "해제하기" : "장착하기";
            SetTargetActive(consume.gameObject, item is ConsumableItemDataSO);
            consume.interactable = false;
            remove.interactable = selected.HasValue && (!state.IsEquipped || selected.Value.Count > 1);
        }

        public void SetVisible(bool visible)
        {
            if (previewPanel == null) return;
            bool changed = previewPanel.activeSelf != visible;
            SetTargetActive(previewPanel, visible);
            SetTargetActive(interactHint, IsVisible && _state?.SelectedItem?.Item != null);
            if (changed) VisibilityChanged?.Invoke(IsVisible);
        }

        private void HandleEquip() => OnEquipRequested?.Invoke();
        private void HandleRemove()
        {
            var selected = _state?.SelectedItem;
            if (selected.HasValue) OnRemoveRequested?.Invoke(selected.Value, _state.IsEquipped);
        }
    }
}
