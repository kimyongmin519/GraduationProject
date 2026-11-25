using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.UI
{
    public class ItemDetailUI : MonoBehaviour
    {
        public GameObject body;
        public Image itemIcon;
        public TMP_Text nameText;
        public TMP_Text statText;
        public TMP_Text descriptionText;
        public Button equipButton;
        public TMP_Text equipButtonText;

        private AbstractItemDataSO selected;

        private void Awake()
        {
            equipButton.onClick.AddListener(ClickEquip);
            body.SetActive(false);
        }

        private void OnEnable()
        {
            InventorySlot.OnSlotClicked += Show;
            PlayerEquipment.OnEquipmentChanged += OnEquipmentChanged;
        }

        private void OnDisable()
        {
            InventorySlot.OnSlotClicked -= Show;
            PlayerEquipment.OnEquipmentChanged -= OnEquipmentChanged;
        }

        private void Show(AbstractItemDataSO item)
        {
            selected = item;
            body.SetActive(true);

            itemIcon.sprite = item.icon;
            nameText.text = item.itemName;
            statText.text = GetStatText(item);
            descriptionText.text = item.description;

            RefreshButton();
        }

        public static string GetStatText(AbstractItemDataSO item)
        {
            if (item is WeaponDataSO weapon)
                return "공격력 " + weapon.BaseDamage;
            if (item is ArmorDataSO armor)
                return "방어력 " + armor.defense;
            if (item is ArtifactDataSO artifact)
                return "쿨타임 " + artifact.cooldown + "초";
            if (item is ConsumableItemDataSO consumable)
                return "회복량 " + consumable.healAmount;
            return "";
        }

        private void OnEquipmentChanged(EquipmentItemDataSO newItem, EquipmentItemDataSO oldItem)
        {
            RefreshButton();
        }

        private void RefreshButton()
        {
            if (selected == null)
                return;

            bool canEquip = selected is WeaponDataSO || selected is ArmorDataSO;
            equipButton.gameObject.SetActive(canEquip);

            if (canEquip)
                equipButtonText.text = PlayerEquipment.Instance.IsEquipped(selected) ? "해제" : "장착";
        }

        private void ClickEquip()
        {
            EquipmentItemDataSO equipment = (EquipmentItemDataSO)selected;

            if (PlayerEquipment.Instance.IsEquipped(equipment))
                PlayerEquipment.Instance.Unequip(equipment);
            else
                PlayerEquipment.Instance.Equip(equipment);
        }
    }
}
