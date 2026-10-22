using UnityEngine;

namespace Member.KDH._03.Scripts.Item.DataSO
{
    [CreateAssetMenu(fileName = "Artifact", menuName = "Item/Artifact", order = 1)]
    public class ArtifactDataSO : EquipmentItemDataSO
    {
        public float cooldown = 5f;
    }
}
