using System;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerWeaponHolder : AbstractWeaponHolder, IWeaponAttackProvider
    {
        [field:SerializeField] public AbstractPlayerWeapon CurrentEquipWeapon { get; private set; }

        public event Action<WeaponType> OnWeaponChanged;
        public bool IsCombatLocked { get; private set; }

        // 전투 판정 시스템에서 전투 시작/종료 시 호출한다. 스킬 종료로 해제하지 않는다.
        public void SetCombatLocked(bool locked) => IsCombatLocked = locked;

        public bool TryGetAttack(WeaponAttackType type, out WeaponAttackSelection selection)
        {
            selection = default;
            if (CurrentEquipWeapon == null || CurrentEquipWeapon.WeaponData == null) return false;
            WeaponDataSO data = CurrentEquipWeapon.WeaponData;
            if (!data.TryGetAttack(type, out WeaponAttackDataSO attack)) return false;
            selection = new WeaponAttackSelection(CurrentEquipWeapon, data.BaseDamage, attack);
            return true;
        }

        public bool TryChangeWeapon(AbstractPlayerWeapon weapon)
        {
            if (_owner == null || IsCombatLocked
                || (_owner.GetModule<PlayerSkillModule>()?.IsUsingSkill ?? false)
                || weapon == null || weapon.WeaponData == null) return false;
            CurrentEquipWeapon = weapon;
            OnWeaponChanged?.Invoke(weapon.WeaponData.WeaponType);
            return true;
        }

        private void Start()
        {
            ChangeWeapon();
        }

        public void ChangeWeapon()
        {
            if (CurrentEquipWeapon != null)
                TryChangeWeapon(CurrentEquipWeapon);
        }
    }
}
