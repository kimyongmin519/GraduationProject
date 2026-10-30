using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Item
{
    public class PlayerArmorSync : MonoBehaviour
    {
        public string boneName = "mixamorig:Spine2";

        private Transform armorRoot;
        private GameObject armorObject;

        private void Start()
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            foreach (Transform child in player.GetComponentsInChildren<Transform>())
            {
                if (child.name == boneName)
                    armorRoot = child;
            }

            PlayerEquipment.OnEquipmentChanged += OnEquipmentChanged;
        }

        private void OnDestroy()
        {
            PlayerEquipment.OnEquipmentChanged -= OnEquipmentChanged;
        }

        private void OnEquipmentChanged()
        {
            if (armorObject != null)
                Destroy(armorObject);

            ArmorDataSO armor = PlayerEquipment.Instance.armor;
            if (armor == null || armor.armorPrefab == null)
                return;

            armorObject = Instantiate(armor.armorPrefab, armorRoot);
            armorObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }
    }
}
