using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerWeaponSocketModule : MonoBehaviour, IModule
    {
        private const int HandSource = 0;
        private const int SwordBackSource = 1;
        private const int AxeBackSource = 2;
        private const int GreatSwordBackSource = 3;

        private PlayerWeaponHolder _weaponHolder;
        [SerializeField] private MultiParentConstraint constraint;
        private bool _isOnBack;

        public bool IsOnBack => _isOnBack;

        public void Initialize(ModuleOwner owner)
        {
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
            _weaponHolder.OnWeaponChanged += ApplySocket;
        }

        public void ShowInHand() => SetOnBack(false);

        public void ShowOnBack() => SetOnBack(true);

        public void SetOnBack(bool onBack)
        {
            _isOnBack = onBack;
            ApplySocket(_weaponHolder.CurrentWeaponData?.WeaponType ?? WeaponType.Hand);
        }

        private void ApplySocket(WeaponType weaponType)
        {
            // Player 프리팹의 WeaponFollow Source Objects 순서를 사용한다.
            int source = _isOnBack ? weaponType switch
            {
                WeaponType.Sword => SwordBackSource,
                WeaponType.Axe => AxeBackSource,
                WeaponType.GrateSword => GreatSwordBackSource,
                _ => HandSource
            } : HandSource;

            var sources = constraint.data.sourceObjects;
            for (int i = 0; i < sources.Count; i++)
                sources.SetWeight(i, i == source ? 1f : 0f);

            constraint.data.sourceObjects = sources;
        }

        private void OnDestroy()
        {
            if (_weaponHolder != null) _weaponHolder.OnWeaponChanged -= ApplySocket;
        }
    }
}
