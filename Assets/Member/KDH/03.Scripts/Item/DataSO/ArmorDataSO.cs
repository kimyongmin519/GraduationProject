using UnityEngine;

namespace Member.KDH._03.Scripts.Item.DataSO
{
    public enum ArmorType
    {
        Helmet,
        Armor,
        Boots
    }

    [CreateAssetMenu(fileName = "Armor", menuName = "Item/Armor", order = 0)]
    public class ArmorDataSO : EquipmentItemDataSO
    {
        public ArmorType armorType = ArmorType.Armor;
        public int defense;
        public GameObject armorPrefab;

        public string[] GetBoneNames()
        {
            if (armorType == ArmorType.Helmet)
                return new[] { "mixamorig:Head" };

            if (armorType == ArmorType.Boots)
                return new[] { "mixamorig:LeftFoot", "mixamorig:RightFoot" };

            return new[] { "mixamorig:Spine2" };
        }
    }
}
