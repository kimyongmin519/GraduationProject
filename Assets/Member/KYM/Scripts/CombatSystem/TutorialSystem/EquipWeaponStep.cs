using System;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class EquipWeaponStep :  TutorialStep
    {
        [SerializeField] private PlayerWeaponHolder weaponHolder;
        [SerializeField] private WeaponDataSO targetWeapon;

        private void Start()
        {
            if (weaponHolder != null || targetWeapon != null)
                Debug.LogError($"웹폰 홀더 또는 타겟 웹폰 데이터 안 넣었어 시발아!!! {gameObject.name}");
        }

        public override void Begin()
        {
            weaponHolder.OnWeaponChanged += HandleWeaponChanged;
        }

        public override void End()
        {
            weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
        }
        private void HandleWeaponChanged(WeaponType type) => CheckEquippedWeapon();
        
        private void CheckEquippedWeapon()
        {
            if (weaponHolder.CurrentWeaponData != targetWeapon)
                return;

            Complete();
        }

    }
}