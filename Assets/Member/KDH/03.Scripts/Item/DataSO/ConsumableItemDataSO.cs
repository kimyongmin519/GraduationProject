using UnityEngine;

namespace Member.KDH._03.Scripts.Item.DataSO
{
    [CreateAssetMenu(fileName = "New Consumable Item", menuName = "Item/Consumable Item")]
    public class ConsumableItemDataSO : AbstractItemDataSO
    {
        public int healAmount;
    }
}
