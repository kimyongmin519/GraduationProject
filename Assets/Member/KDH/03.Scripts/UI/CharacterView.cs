using Member.KDH._03.Scripts.Item;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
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

        private void OnEnable()
        {
            PlayerEquipment.OnEquipmentChanged += RefreshWeapon;
        }

        private void OnDisable()
        {
            PlayerEquipment.OnEquipmentChanged -= RefreshWeapon;
        }

        private void Start()
        {
            RefreshWeapon();
        }

        public void Rotate(float amount)
        {
            model.Rotate(0f, -amount * rotateSpeed, 0f);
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

        private void SetLayer(Transform target, int layer)
        {
            target.gameObject.layer = layer;

            foreach (Transform child in target)
                SetLayer(child, layer);
        }
    }
}
