using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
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
        private InventoryItem _dragged; // 끌고 있을 때만 있음
        private Category _category;

        protected override void OnInitialize()
        {
            View.Slots.Clicked += Select;
            View.Slots.RightClicked += ToggleEquipAt;
            View.Slots.DragStarted += StartDrag;
            View.Slots.Dragged += MoveDrag;
            View.Slots.DragEnded += EndDrag;
            View.AllTab.Button.onClick.AddListener(() => ChangeCategory(Category.All));
            View.WeaponTab.Button.onClick.AddListener(() => ChangeCategory(Category.Weapon));
            View.ArmorTab.Button.onClick.AddListener(() => ChangeCategory(Category.Armor));
            View.EquipButton.Button.onClick.AddListener(ToggleEquip);
            View.UnequipButton.Button.onClick.AddListener(ToggleEquip);
            View.RemoveButton.Button.onClick.AddListener(AskRemoveCount);
            View.Quantity.Confirmed += count => _model.Remove(_selected, count);
        }

        protected override void OnOpen()
        {
            RequestClose(UIType.Main); // 여닫는 동안 HUD가 비친다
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
            if (gameObject.scene.isLoaded) RequestOpen(UIType.Main); // 씬이 사라지는 중에는 열지 않는다
            if (_model != null) _model.Changed -= Refresh;
            _model = null;
            _preview?.Hide();
            _preview = null;
            _selected = null;
            _dragged = null;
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

        // 우클릭은 고르면서 바로 장착하거나 해제한다.
        private void ToggleEquipAt(int index)
        {
            Select(index);
            ToggleEquip();
        }

        // 장착할 수 있는 것만 끌린다.
        private void StartDrag(int index)
        {
            if (_model == null) return; // 누른 채 닫으면 닫히는 동안 불린다.
            Select(index);
            if (!_model.CanEquip(_selected)) return;

            _dragged = _selected;
            bool isNew = !_model.IsEquipped(_dragged);
            View.StartDrag(index, _dragged.ItemData.ItemIcon, isNew);
            if (isNew) _preview?.TryOn(_dragged.ItemData);
        }

        private void MoveDrag(Vector2 position)
        {
            if (_dragged == null) return;
            if (_model.CanEquip(_dragged)) View.MoveDrag(position, CanDrop(position));
            else CancelDrag(); // 끄는 중에 전투가 시작됨
        }

        private void EndDrag(Vector2 position)
        {
            if (_dragged == null) return;
            if (!CanDrop(position))
            {
                CancelDrag();
                return;
            }

            InventoryItem item = _dragged;
            StopDrag();
            _model.ToggleEquip(item);
        }

        // 이미 장착한 것은 끌어도 바뀌지 않는다.
        private bool CanDrop(Vector2 position) =>
            !_model.IsEquipped(_dragged) && View.IsOverPart(_dragged.ItemData, position);

        private void CancelDrag()
        {
            _dragged = null;
            _preview?.StopTryOn();
            View.ReturnDrag();
        }

        private void StopDrag()
        {
            _dragged = null;
            _preview?.StopTryOn();
            View.StopDrag();
        }

        // 하나뿐이면 묻지 않고 버린다.
        private void AskRemoveCount()
        {
            int max = _model.GetRemovableCount(_selected);
            if (max > 1) View.Quantity.Open("몇 개를 버릴까?", max);
            else _model.Remove(_selected, max);
        }

        private void Refresh()
        {
            StopDrag(); // 칸의 순서가 바뀌었을 수 있음
            _items.Clear();
            if (_model != null)
            {
                _items.AddRange(_model.Items.Where(IsInCategory));
                View.ShowCount(_model.Items.Count(), _model.Capacity);
            }
            if (!_items.Contains(_selected)) _selected = _items.FirstOrDefault();

            RefreshTab();
            View.ShowItems(_items);
            RefreshMarks();
            RefreshSelection();
        }

        private void RefreshTab()
        {
            (InventoryTab tab, string label) = _category switch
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

            View.ShowDifference(_model.GetStatDifference(_selected));
            View.ShowButtons(_selected.ItemData is WeaponDataSO or ArmorDataSO, _model.IsEquipped(_selected),
                _model.CanEquip(_selected), _model.GetRemovableCount(_selected) > 0);
        }
    }
}
