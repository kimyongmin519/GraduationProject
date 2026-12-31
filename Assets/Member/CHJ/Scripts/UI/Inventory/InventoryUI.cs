using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
using UnityEngine.UI;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;

namespace Member.CHJ.Scripts.UI.Inventory
{
    public class InventoryUI : AbstractUI<InventoryView>, IWindowUI
    {
        private enum Category { All, Weapon, Armor }

        [SerializeField, Tooltip("인벤토리를 요청할 채널")] private GameEventChannelSO playerChannel;

        private readonly List<InventoryItem> _items = new();
        private IInventoryModel _model;
        private IPlayerPreview _preview;
        private InventoryItem _selected; // 목록이 비었을 때만 null
        private Category _category;

        protected override void OnInitialize()
        {
            View.Slots.Clicked += Select;
            View.AllTab.onClick.AddListener(() => ChangeCategory(Category.All));
            View.WeaponTab.onClick.AddListener(() => ChangeCategory(Category.Weapon));
            View.ArmorTab.onClick.AddListener(() => ChangeCategory(Category.Armor));
            View.EquipButton.onClick.AddListener(ToggleEquip);
            View.UnequipButton.onClick.AddListener(ToggleEquip);
            View.RemoveButton.onClick.AddListener(AskRemoveCount);
            View.Quantity.Confirmed += count => _model.Remove(_selected, count);
        }

        protected override void OnOpen()
        {
            playerChannel.RaiseEvent(InventoryEvents.Request.InitData());
            _model = InventoryEvents.Request.Model;
            if (_model != null) _model.Changed += Refresh;
            else Debug.LogWarning("인벤토리 요청에 답한 곳이 없습니다.", this);
            playerChannel.RaiseEvent(InventoryEvents.PreviewRequest.InitData());
            _preview = InventoryEvents.PreviewRequest.Preview;
            _preview?.Show();
            Refresh();
        }

        protected override void OnClose()
        {
            if (_model != null) _model.Changed -= Refresh;
            _model = null;
            _preview?.Hide();
            _preview = null;
            _selected = null;
        }

        private void ChangeCategory(Category category)
        {
            _category = category;
            Refresh();
        }

        private void Select(int index)
        {
            _selected = _items[index];
            RefreshSelection();
        }

        private void ToggleEquip() => _model.ToggleEquip(_selected);

        // 하나뿐이면 묻지 않고 버린다.
        private void AskRemoveCount()
        {
            int max = _model.GetRemovableCount(_selected);
            if (max > 1) View.Quantity.Open("몇 개를 버릴까?", max);
            else _model.Remove(_selected, max);
        }

        private void Refresh()
        {
            _items.Clear();
            if (_model != null) _items.AddRange(_model.Items.Where(IsInCategory));
            if (!_items.Contains(_selected)) _selected = _items.FirstOrDefault();

            RefreshTab();
            View.ShowItems(_items);
            RefreshMarks();
            RefreshSelection();
        }

        private void RefreshTab()
        {
            (Button tab, string label) = _category switch
            {
                Category.Weapon => (View.WeaponTab, "무기"),
                Category.Armor => (View.ArmorTab, "방어구"),
                _ => (View.AllTab, "전체")
            };
            View.ShowTab(tab, label);
        }

        private void RefreshMarks()
        {
            playerChannel.RaiseEvent(InventoryEvents.HighlightRequest.InitData());
            AbstractItemDataSO target = InventoryEvents.HighlightRequest.Item;
            for (int i = 0; i < _items.Count; i++)
            {
                bool isEquipped = _model.IsEquipped(_items[i]);
                View.Slots[i].SetEquipped(isEquipped);
                View.Slots[i].SetHighlight(_items[i].ItemData == target && !isEquipped);
            }
        }

        private bool IsInCategory(InventoryItem item) => _category switch
        {
            Category.Weapon => item.ItemData is WeaponDataSO,
            Category.Armor => item.ItemData is ArmorDataSO,
            _ => true
        };

        private void RefreshSelection()
        {
            for (int i = 0; i < _items.Count; i++) View.Slots[i].SetSelected(_items[i] == _selected);
            View.Quantity.Close(); // 개수가 바뀌었을 수 있어서 다시 열게 함
            View.ShowInfo(_selected?.ItemData);
            if (_selected == null) return;

            View.ShowButtons(_selected.ItemData is WeaponDataSO or ArmorDataSO, _model.IsEquipped(_selected),
                _model.CanEquip(_selected), _model.GetRemovableCount(_selected) > 0);
        }
    }
}
