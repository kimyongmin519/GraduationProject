using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player.Combat;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class EquipWeaponObjective : TutorialObjective
    {
        private readonly EquipWeaponObjectiveDataSO _data;
        private readonly PlayerWeaponHolder _weaponHolder;

        public EquipWeaponObjective(
            EquipWeaponObjectiveDataSO data,
            TutorialContext context) : base(data)
        {
            _data = data;
            _weaponHolder =
                context.Player.GetModule<PlayerWeaponHolder>();
        }

        protected override void OnBegin()
        {
            _weaponHolder.OnWeaponChanged += HandleWeaponChanged;
            CheckEquippedWeapon();
        }

        protected override void OnEnd()
        {
            _weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
        }

        private void HandleWeaponChanged(WeaponType type)
        {
            CheckEquippedWeapon();
        }

        private void CheckEquippedWeapon()
        {
            if (_weaponHolder.CurrentWeaponData != _data.TargetWeapon)
                return;

            AddProgress();
        }
    }
}