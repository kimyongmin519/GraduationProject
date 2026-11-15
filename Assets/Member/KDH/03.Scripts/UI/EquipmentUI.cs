using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.UI
{
    public class EquipmentUI : MonoBehaviour
    {
        public InventorySlot helmetSlot;
        public InventorySlot armorSlot;
        public InventorySlot bootsSlot;
        public InventorySlot weaponSlot;

        private void OnEnable()
        {
            PlayerEquipment.OnEquipmentChanged += OnEquipmentChanged;
            Refresh();
        }

        private void OnDisable()
        {
            PlayerEquipment.OnEquipmentChanged -= OnEquipmentChanged;
        }

        private void OnEquipmentChanged(EquipmentItemDataSO newItem, EquipmentItemDataSO oldItem)
        {
            Refresh();
        }

        private void Refresh()
        {
            PlayerEquipment equipment = PlayerEquipment.Instance;

            Show(helmetSlot, equipment.helmet);
            Show(armorSlot, equipment.armor);
            Show(bootsSlot, equipment.boots);
            Show(weaponSlot, equipment.weapon);
        }

        private void Show(InventorySlot slot, AbstractItemDataSO item)
        {
            if (item == null)
                slot.SetEmpty();
            else
                slot.SetItem(item, 1);
        }
    }
}
