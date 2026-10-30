using UnityEngine;

namespace Member.KDH._03.Scripts.Item.DataSO
{
    [CreateAssetMenu(fileName = "Armor", menuName = "Item/Armor", order = 0)]
    public class ArmorDataSO : EquipmentItemDataSO
    {
        public int defense;
        public GameObject armorPrefab;
    }
}
