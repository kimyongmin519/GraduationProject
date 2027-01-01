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
        private static readonly Color Better = new Color32(147, 173, 98, 255);
        private static readonly Color Worse = new Color32(207, 90, 92, 255);
        private static readonly Color Same = new Color32(171, 164, 174, 255);

        [field: SerializeField] public SlotGroup Slots { get; private set; }
        [field: SerializeField] public InventoryTab AllTab { get; private set; }
        [field: SerializeField] public InventoryTab WeaponTab { get; private set; }
        [field: SerializeField] public InventoryTab ArmorTab { get; private set; }
        [field: SerializeField] public InfoButton EquipButton { get; private set; }
        [field: SerializeField] public InfoButton UnequipButton { get; private set; }
        [field: SerializeField] public InfoButton RemoveButton { get; private set; }
        [field: SerializeField] public QuantityWindow Quantity { get; private set; }

        [Header("칸 위아래의 글자")]
        [SerializeField] private TMP_Text tabName;
        [SerializeField, Tooltip("찬 칸 수/전체 칸 수")] private TMP_Text itemCount;
        [SerializeField, Tooltip("우클릭 안내. 장착하거나 해제할 수 있을 때만 나옴")] private GameObject equipHint;
        [SerializeField] private TMP_Text equipHintLabel;

        [Header("정보판")]
        [SerializeField] private GameObject info;
        [SerializeField, Tooltip("아이템이 하나도 없을 때")] private GameObject emptyText;
        [SerializeField] private Image itemIcon;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text itemKind;
        [SerializeField] private GameObject statIconBox;
        [SerializeField] private Image statIcon;
        [SerializeField] private TMP_Text statValue;
        [SerializeField] private TMP_Text statName;
        [SerializeField, Tooltip("장착한 것과의 차이")] private TMP_Text statDifference;
        [SerializeField] private Sprite attackIcon;
        [SerializeField] private Sprite defenseIcon;
        [SerializeField] private TMP_Text description;
        [SerializeField] private GameObject equippedText;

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

        public void ShowTab(InventoryTab selected, string label)
        {
            foreach (InventoryTab tab in new[] { AllTab, WeaponTab, ArmorTab }) tab.SetSelected(tab == selected);
            tabName.text = label;
        }

        public void ShowCount(int count, int capacity) => itemCount.text = $"{count}<color=#aba4ae>/{capacity}</color>";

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
            if (item == null)
            {
                equipHint.SetActive(false);
                return;
            }

            itemIcon.sprite = item.ItemIcon;
            itemIcon.enabled = item.ItemIcon != null;
            itemName.text = item.AssetName;
            description.text = item.GetDescription();
            description.gameObject.SetActive(!string.IsNullOrEmpty(item.GetDescription()));
            ShowStat(item);
        }

        // 견줄 것이 없으면 null
        public void ShowDifference(float? difference)
        {
            statDifference.gameObject.SetActive(difference != null);
            if (difference is not { } value) return;
            statDifference.text = value.ToString("+0.##;-0.##;0");
            statDifference.color = value > 0f ? Better : value < 0f ? Worse : Same;
        }

        public void ShowButtons(bool isGear, bool isEquipped, bool canEquip, bool canRemove)
        {
            EquipButton.Show(isGear && !isEquipped, canRemove, canEquip);
            UnequipButton.Show(isEquipped, canRemove, canEquip);
            RemoveButton.Show(canRemove, isGear, true);
            equippedText.SetActive(isEquipped);
            equipHint.SetActive(canEquip);
            equipHintLabel.text = isEquipped ? "해제" : "장착";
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
            (string kind, Sprite icon, string value, string label) = item switch
            {
                WeaponDataSO weapon => ("무기", attackIcon, $"{weapon.BaseDamage:0.##}", "공격력"),
                ArmorDataSO armor => ("방어구", defenseIcon, armor.defense.ToString(), "방어력"),
                ConsumableItemDataSO consumable => ("소모품", null, consumable.healAmount.ToString(), "회복량"),
                _ => ("", null, "", "")
            };
            itemKind.text = kind;
            statIconBox.SetActive(icon != null);
            statIcon.sprite = icon;
            statValue.text = value;
            statName.text = label;
        }
    }
}
