using System.Collections.Generic;
using Member.CHJ.Scripts.UI.CommonElement;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;
using ConsumableItemDataSO = Member.KDH._03.Scripts.Item.DataSO.ConsumableItemDataSO;

namespace Member.CHJ.Scripts.UI.Inventory
{
    public class InventoryView : UIView
    {
        [field: SerializeField] public SlotGroup Slots { get; private set; }
        [field: SerializeField] public Button AllTab { get; private set; }
        [field: SerializeField] public Button WeaponTab { get; private set; }
        [field: SerializeField] public Button ArmorTab { get; private set; }
        [field: SerializeField] public Button EquipButton { get; private set; }
        [field: SerializeField] public Button UnequipButton { get; private set; }
        [field: SerializeField] public Button RemoveButton { get; private set; }
        [field: SerializeField] public QuantityWindow Quantity { get; private set; }

        [Header("탭")]
        [SerializeField] private Sprite tabSprite;
        [SerializeField] private Sprite selectedTabSprite;
        [SerializeField] private TMP_Text tabName;

        [Header("정보판")]
        [SerializeField] private GameObject info;
        [SerializeField, Tooltip("아이템이 하나도 없을 때")] private GameObject emptyText;
        [SerializeField] private Image itemIcon;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private GameObject statIconBox;
        [SerializeField] private Image statIcon;
        [SerializeField] private TMP_Text statValue;
        [SerializeField] private TMP_Text statName;
        [SerializeField] private Sprite attackIcon;
        [SerializeField] private Sprite defenseIcon;
        [SerializeField] private TMP_Text description;
        [SerializeField] private GameObject equippedText;
        [SerializeField] private TMP_Text equipLabel;
        [SerializeField] private TMP_Text unequipLabel;
        [SerializeField, Tooltip("장착할 수 있을 때")] private GameObject equipHint;

        [Header("끌어서 장착")]
        [SerializeField] private DragIcon dragIcon;
        [SerializeField, Tooltip("입혀 본 모습")] private GameObject tryOn;
        [SerializeField, Tooltip("무기를 놓을 자리")] private RectTransform weaponArea;
        [SerializeField, Tooltip("방어구를 놓을 자리")] private RectTransform armorArea;

        private Slot _draggedSlot;

        public override void Hide()
        {
            StopDrag();
            base.Hide();
        }

        public void ShowTab(Button selected, string label)
        {
            foreach (Button tab in new[] { AllTab, WeaponTab, ArmorTab })
                tab.image.sprite = tab == selected ? selectedTabSprite : tabSprite;
            tabName.text = label;
        }

        public void ShowItems(IReadOnlyList<InventoryItem> items)
        {
            Slots.SetCount(items.Count);
            for (int i = 0; i < items.Count; i++)
            {
                int count = items[i].StackSize;
                Slots[i].Set(items[i].ItemData.ItemIcon, count > 1 ? count.ToString() : "");
            }
        }

        // 고른 아이템이 없으면 null
        public void ShowInfo(AbstractItemDataSO item)
        {
            info.SetActive(item != null);
            emptyText.SetActive(item == null);
            if (item == null) return;

            itemIcon.sprite = item.ItemIcon;
            itemIcon.enabled = item.ItemIcon != null;
            itemName.text = item.AssetName;
            description.text = item.GetDescription();
            ShowStat(item);
        }

        public void ShowButtons(bool isGear, bool isEquipped, bool canEquip, bool canRemove)
        {
            EquipButton.gameObject.SetActive(isGear && !isEquipped);
            UnequipButton.gameObject.SetActive(isEquipped);
            RemoveButton.gameObject.SetActive(canRemove);
            EquipButton.interactable = UnequipButton.interactable = canEquip;
            equipLabel.alpha = unequipLabel.alpha = canEquip ? 1f : 0.25f;
            equippedText.SetActive(isEquipped);
            equipHint.SetActive(isGear && !isEquipped && canEquip);
        }

        public void StartDrag(int index, Sprite icon, bool isTryingOn)
        {
            StopDrag();
            _draggedSlot = Slots[index];
            _draggedSlot.SetDragged(true);
            dragIcon.Begin(icon, _draggedSlot.transform.position);
            tryOn.SetActive(isTryingOn);
        }

        public void MoveDrag(Vector2 position, bool canDrop) => dragIcon.MoveTo(position, canDrop);

        // 아이콘이 칸으로 돌아간 뒤에 끝난다.
        public void ReturnDrag()
        {
            tryOn.SetActive(false);
            dragIcon.Return(StopDrag);
        }

        public void StopDrag()
        {
            tryOn.SetActive(false);
            dragIcon.Hide();
            if (_draggedSlot != null) _draggedSlot.SetDragged(false);
            _draggedSlot = null;
        }

        public bool IsOverPart(AbstractItemDataSO item, Vector2 position) =>
            RectTransformUtility.RectangleContainsScreenPoint(item is WeaponDataSO ? weaponArea : armorArea, position);

        private void ShowStat(AbstractItemDataSO item)
        {
            (Sprite icon, string value, string label) = item switch
            {
                WeaponDataSO weapon => (attackIcon, $"{weapon.BaseDamage:0.##}", "공격력"),
                ArmorDataSO armor => (defenseIcon, armor.defense.ToString(), "방어력"),
                ConsumableItemDataSO consumable => (null, consumable.healAmount.ToString(), "회복량"),
                _ => (null, "", "")
            };
            statIconBox.SetActive(icon != null);
            statIcon.sprite = icon;
            statValue.text = value;
            statName.text = label;
        }
    }
}
