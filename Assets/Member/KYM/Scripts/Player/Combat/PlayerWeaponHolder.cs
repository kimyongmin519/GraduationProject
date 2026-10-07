using System;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerWeaponHolder : AbstractWeaponHolder
    {
        [field:SerializeField] public AbstractPlayerWeapon CurrentEquipWeapon { get; private set; }

        public event Action<WeaponType> OnWeaponChanged;

        private void Start()
        {
            ChangeWeapon();
        }

        public void ChangeWeapon()
        {
            //아직 이벤트 테스트 용
            OnWeaponChanged?.Invoke(CurrentEquipWeapon.WeaponData.WeaponType);
        }
    }
}