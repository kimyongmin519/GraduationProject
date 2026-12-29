using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;
using ConsumableItemDataSO = Member.KDH._03.Scripts.Item.DataSO.ConsumableItemDataSO;

namespace Member.CHJ.Scripts.UI.Inventory
{
    public class InventoryUI : AbstractUI<InventoryView>, IWindowUI
    {
        private enum Category { All, Weapon, Armor }

        [SerializeField, Tooltip("인벤토리를 요청할 채널")] private GameEventChannelSO playerChannel;

        private readonly List<InventoryItem> _items = new();
        private InventoryBridge _bridge;
        private InventoryItem _selected;
        private Category _category;

        protected override void OnInitialize()
        {
            View.Slots.Clicked += Select;
            View.Slots.Hovered += Select;
            View.AllTab.onClick.AddListener(() => ChangeCategory(Category.All));
            View.WeaponTab.onClick.AddListener(() => ChangeCategory(Category.Weapon));
            View.ArmorTab.onClick.AddListener(() => ChangeCategory(Category.Armor));
        }

        protected override void OnOpen()
        {
            playerChannel.RaiseEvent(InventoryEvents.Request.InitData());
            AbstractInventory inventory = InventoryEvents.Request.Inventory;
            if (inventory != null)
            {
                _bridge = new InventoryBridge(inventory);
                _bridge.Changed += Refresh;
            }
            else Debug.LogWarning("인벤토리 요청에 답한 곳이 없습니다.", this);
            Refresh();
        }

        protected override void OnClose()
        {
            _bridge?.Dispose();
            _bridge = null;
            _selected = null;
        }

        private void ChangeCategory(Category category)
        {
            _category = category;
            _selected = null;
            Refresh();
        }

        private void Select(int index)
        {
            _selected = _items[index];
            RefreshPreview();
        }

        private void Refresh()
        {
            _items.Clear();
            if (_bridge != null) _items.AddRange(_bridge.Items.Where(IsInCategory));
            if (!_items.Contains(_selected)) _selected = null;

            View.ShowItems(_items);
            RefreshPreview();
        }

        private bool IsInCategory(InventoryItem item) => _category switch
        {
            Category.Weapon => item.ItemData is WeaponDataSO,
            Category.Armor => item.ItemData is ArmorDataSO,
            _ => true
        };

        private void RefreshPreview()
        {
            AbstractItemDataSO item = _selected?.ItemData;
            if (item == null) View.ShowPreview(null, "", "");
            else View.ShowPreview(item.ItemIcon, item.AssetName, Describe(item));
        }

        private static string Describe(AbstractItemDataSO item)
        {
            string stat = item switch
            {
                WeaponDataSO weapon => $"공격력 {weapon.BaseDamage:0.##}\n\n",
                ArmorDataSO armor => $"방어력 {armor.defense}\n\n",
                ConsumableItemDataSO consumable => $"회복량 {consumable.healAmount}\n\n",
                _ => ""
            };
            return stat + item.GetDescription();
        }
    }
}
