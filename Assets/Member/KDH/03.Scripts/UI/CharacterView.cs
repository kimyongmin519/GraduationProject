using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KDH._03.Scripts.UI
{
    public class CharacterView : MonoBehaviour
    {
        public Camera previewCamera;
        public Transform model;
        public Transform weaponRoot;
        public string armorBoneName = "mixamorig:Spine2";
        public float rotateSpeed = 0.5f;

        private GameObject weaponObject;
        private GameObject armorObject;
        private Transform armorRoot;

        private void OnEnable()
        {
            PlayerEquipment.OnEquipmentChanged += OnEquipmentChanged;
        }

        private void OnDisable()
        {
            PlayerEquipment.OnEquipmentChanged -= OnEquipmentChanged;
        }

        private void Start()
        {
            foreach (Transform child in model.GetComponentsInChildren<Transform>())
            {
                if (child.name == armorBoneName)
                    armorRoot = child;
            }

            RefreshWeapon();
            RefreshArmor();
        }

        public void Rotate(float amount)
        {
            model.Rotate(0f, -amount * rotateSpeed, 0f);
        }

        private void OnEquipmentChanged(EquipmentItemDataSO newItem, EquipmentItemDataSO oldItem)
        {
            if (newItem is WeaponDataSO || oldItem is WeaponDataSO)
                RefreshWeapon();

            if (newItem is ArmorDataSO || oldItem is ArmorDataSO)
                RefreshArmor();
        }

        private void RefreshWeapon()
        {
            if (weaponObject != null)
                Destroy(weaponObject);

            WeaponDataSO weapon = PlayerEquipment.Instance.weapon;
            if (weapon == null || weapon.WeaponType == WeaponType.Hand)
                return;

            weaponObject = Instantiate(weapon.WeaponPrefab, weaponRoot).gameObject;
            weaponObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            SetLayer(weaponObject.transform, gameObject.layer);
        }

        private void RefreshArmor()
        {
            if (armorRoot == null)
                return;

            if (armorObject != null)
                Destroy(armorObject);

            ArmorDataSO armor = PlayerEquipment.Instance.armor;
            if (armor == null || armor.armorPrefab == null)
                return;

            armorObject = Instantiate(armor.armorPrefab, armorRoot);
            armorObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            SetLayer(armorObject.transform, gameObject.layer);
        }

        private void SetLayer(Transform target, int layer)
        {
            target.gameObject.layer = layer;

            foreach (Transform child in target)
                SetLayer(child, layer);
        }
    }
}
