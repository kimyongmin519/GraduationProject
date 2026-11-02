using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.UI
{
    public class EquipmentUI : MonoBehaviour
    {
        public InventorySlot weaponSlot;
        public InventorySlot armorSlot;
        public InventorySlot[] artifactSlots;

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

            Show(weaponSlot, equipment.weapon);
            Show(armorSlot, equipment.armor);

            for (int i = 0; i < artifactSlots.Length; i++)
            {
                Show(artifactSlots[i], equipment.artifacts[i]);
            }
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
