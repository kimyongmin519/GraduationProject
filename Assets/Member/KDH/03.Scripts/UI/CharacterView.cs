using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Member.KDH._03.Scripts.UI
{
    public class CharacterView : MonoBehaviour
    {
        public Camera previewCamera;
        public Transform model;
        public Transform weaponRoot;
        public float rotateSpeed = 0.5f;

        private GameObject weaponObject;
        private Dictionary<ArmorType, List<GameObject>> armorObjects = new Dictionary<ArmorType, List<GameObject>>();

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
            RefreshWeapon();
            RefreshArmor(ArmorType.Helmet);
            RefreshArmor(ArmorType.Armor);
            RefreshArmor(ArmorType.Boots);
        }

        public void Rotate(float amount)
        {
            model.Rotate(0f, -amount * rotateSpeed, 0f);
        }

        private void OnEquipmentChanged(EquipmentItemDataSO newItem, EquipmentItemDataSO oldItem)
        {
            if (newItem is WeaponDataSO || oldItem is WeaponDataSO)
                RefreshWeapon();

            if (newItem is ArmorDataSO newArmor)
                RefreshArmor(newArmor.armorType);

            if (oldItem is ArmorDataSO oldArmor)
                RefreshArmor(oldArmor.armorType);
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

        private void RefreshArmor(ArmorType type)
        {
            if (!armorObjects.ContainsKey(type))
                armorObjects[type] = new List<GameObject>();

            List<GameObject> objects = armorObjects[type];
            ArmorAttach.Remove(objects);
            objects.AddRange(ArmorAttach.Attach(model, PlayerEquipment.Instance.GetArmor(type)));

            foreach (GameObject armorObject in objects)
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
