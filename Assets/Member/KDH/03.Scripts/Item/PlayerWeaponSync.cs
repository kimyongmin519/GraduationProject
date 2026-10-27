using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.KDH._03.Scripts.Item
{
    public class PlayerWeaponSync : MonoBehaviour
    {
        private PlayerWeaponHolder weaponHolder;
        private WeaponDataSO currentWeapon;

        private void Start()
        {
            weaponHolder = FindFirstObjectByType<PlayerWeaponHolder>();
            PlayerEquipment.OnEquipmentChanged += OnEquipmentChanged;
        }

        private void OnDestroy()
        {
            PlayerEquipment.OnEquipmentChanged -= OnEquipmentChanged;
        }

        private void OnEquipmentChanged()
        {
            WeaponDataSO newWeapon = PlayerEquipment.Instance.weapon;
            if (newWeapon == currentWeapon)
                return;

            if (weaponHolder.TryChangeWeapon(newWeapon))
                currentWeapon = newWeapon;
            else
                Debug.LogWarning("전투 중이라 무기를 바꿀 수 없음");
        }
    }
}
