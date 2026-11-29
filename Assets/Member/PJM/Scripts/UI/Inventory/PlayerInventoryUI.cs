using UnityEngine;

using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.PJM.Scripts.Actor;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;

namespace Member.PJM.Scripts.UI.Inventory
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public class PlayerInventoryUI : AbstractUI, IUIWindow
    {
        private enum Category { All, Weapon, Armor }
        [Header("Dependencies")]
        [SerializeField] private GameEventChannelSO inventoryChannel;
        [SerializeField] private CanvasFadeTarget _canvas;

        [Header("Inventory")]
        [SerializeField] private CanvasGroup _panelGroup;
        [SerializeField] private Transform _content;
        [SerializeField] private InventorySlotView _template;
        [SerializeField] private Button _allTab, _weaponTab, _armorTab;

        [Header("Panels")]
        [SerializeField] private InventoryPreviewUI _preview;
        [SerializeField] private InventoryQuantityUI _quantity;
        [SerializeField] private InventoryInteractionMenuUI _interactionMenu;

        private readonly List<InventorySlotView> _slots = new();
        private InventoryStateChanged _state;
        private Category _category;
        private bool _openedCanvas;
        private bool _isOpen;

        public bool IsOpen => _isOpen;
        public CanvasType Type => CanvasType.Popup;
        public void CloseWindow() => Send(InventoryAction.Close);

        private void Awake()
        {
            if (!HasRequiredReferences())
            {
                Debug.LogError("인벤토리 UI의 필수 참조가 연결되지 않았습니다.", this);
                enabled = false;
                return;
            }

            SetTargetActive(_template.gameObject, false);
            _allTab.onClick.AddListener(ShowAll);
            _weaponTab.onClick.AddListener(ShowWeapons);
            _armorTab.onClick.AddListener(ShowArmor);
            SetCanvasGroupVisible(_panelGroup, false);
        }

        private bool HasRequiredReferences() =>
            inventoryChannel != null && _canvas != null && _panelGroup != null && _content != null && _template != null && _template.IsConfigured &&
            _allTab != null && _weaponTab != null && _armorTab != null &&
            _preview != null && _preview.IsConfigured && _quantity != null && _quantity.IsConfigured && _interactionMenu != null;

        private void OnEnable()
        {
            UIManager.Instance.RegisterWindow(this);
            if (inventoryChannel != null) inventoryChannel.AddListener<InventoryStateChanged>(HandleState);
            else Debug.LogError("인벤토리 이벤트 채널이 할당되지 않았습니다.", this);
            if (_preview != null)
            {
                _preview.OnEquipRequested += Equip;
                _preview.OnRemoveRequested += HandleRemoveRequested;
                _preview.VisibilityChanged += HandlePreviewVisibilityChanged;
            }
            if (_quantity != null)
            {
                _quantity.OnConfirmed += ConfirmRemove;
                _quantity.OnClosed += HandleQuantityClosed;
            }
        }

        private void OnDisable()
        {
            Send(InventoryAction.Close);
            if (inventoryChannel != null) inventoryChannel.RemoveListener<InventoryStateChanged>(HandleState);
            if (_preview != null)
            {
                _preview.OnEquipRequested -= Equip;
                _preview.OnRemoveRequested -= HandleRemoveRequested;
                _preview.VisibilityChanged -= HandlePreviewVisibilityChanged;
            }
            if (_quantity != null)
            {
                _quantity.OnConfirmed -= ConfirmRemove;
                _quantity.OnClosed -= HandleQuantityClosed;
            }
            HidePanel();
            if (UIManager.HasInstance) UIManager.Instance.UnregisterWindow(this);
        }

        private void OnDestroy()
        {
            if (_allTab != null) _allTab.onClick.RemoveListener(ShowAll);
            if (_weaponTab != null) _weaponTab.onClick.RemoveListener(ShowWeapons);
            if (_armorTab != null) _armorTab.onClick.RemoveListener(ShowArmor);
            foreach (InventorySlotView slot in _slots) slot.Dispose();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
                Send(_isOpen ? InventoryAction.Close : InventoryAction.Open);
        }

        private void Send(InventoryAction action, int slot = -1, int count = 0)
        {
            if (inventoryChannel != null) inventoryChannel.RaiseEvent(new InventoryRequest(gameObject, action, slot, count));
        }

        private void HandleState(InventoryStateChanged state)
        {
            if (state.Owner != gameObject) return;
            _state = state;
            if (!state.IsOpen) { HidePanel(); return; }
            if (!_isOpen)
            {
                if (!UIManager.Instance.TryOpenWindow(Type, closeOtherWindows: true))
                {
                    Send(InventoryAction.Close);
                    return;
                }
                _openedCanvas = _canvas != null && !_canvas.IsVisible;
                if (_openedCanvas) UIManager.Instance.Show(_canvas.Type);
                _isOpen = true;
                SetCanvasGroupVisible(_panelGroup, true);
                UIManager.Instance.NotifyWindowStateChanged(this);
            }
            _quantity.Reconcile(state);
            Refresh();
        }

        private void HidePanel()
        {
            bool wasOpen = _isOpen;
            if (_preview != null) _preview.SetVisible(false);
            if (_quantity != null) _quantity.Close();
            if (_interactionMenu != null) _interactionMenu.SetAvailable(false);
            _isOpen = false;
            if (wasOpen && UIManager.HasInstance) UIManager.Instance.NotifyWindowStateChanged(this);
            SetCanvasGroupVisible(_panelGroup, false);
            if (_openedCanvas && _canvas != null && UIManager.HasInstance) UIManager.Instance.Hide(_canvas.Type);
            _openedCanvas = false;
        }

        private void ShowAll() => SetCategory(Category.All);
        private void ShowWeapons() => SetCategory(Category.Weapon);
        private void ShowArmor() => SetCategory(Category.Armor);
        private void SetCategory(Category category)
        {
            _category = category;
            _quantity.Close();
            Send(InventoryAction.Select);
        }

        private void Refresh()
        {
            if (_state == null) return;
            var items = _state.Items.Where(x => _category == Category.All ||
                (_category == Category.Weapon && (x.Item is WeaponDataSO || x.Item is WeaponItemDataSO)) ||
                (_category == Category.Armor && x.Item is ArmorDataSO)).ToList();
            int count = items.Count;
            while (_slots.Count < count)
            {
                var instance = Instantiate(_template, _content);
                instance.Initialize(Select, HandleSlotHover);
                _slots.Add(instance);
            }
            for (int i = 0; i < _slots.Count; i++)
                _slots[i].Display(i < count, i < items.Count ? items[i] : (InventorySlotData?)null);
            _preview.Display(_state);
            _preview.SetVisible(true);
            _interactionMenu.SetAvailable(_preview.IsVisible && _state.SelectedItem.HasValue);
        }

        private void HandlePreviewVisibilityChanged(bool visible)
        {
            if (_interactionMenu != null)
                _interactionMenu.SetAvailable(visible && _state?.SelectedItem.HasValue == true);
        }

        private void Select(int slot) { _quantity.Close(); Send(InventoryAction.Select, slot); }
        private void HandleSlotHover(InventorySlotView slot, bool over)
        {
            if (over)
                Select(slot.Slot);
        }
        private void Equip() => Send(InventoryAction.Equip);
        private void HandleRemoveRequested(InventorySlotData item, bool isEquipped)
        {
            _interactionMenu.SetSuspended(true);
            _quantity.Show(item, isEquipped);
        }
        private void HandleQuantityClosed() => _interactionMenu.SetSuspended(false);
        private void ConfirmRemove(int count) => Send(InventoryAction.Remove, count: count);
    }
}
