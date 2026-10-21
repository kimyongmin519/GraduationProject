using System;
using GGMLib.Helpers;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerWeaponHolder : AbstractWeaponHolder, IWeaponAttackProvider, IAfterInitModule
    {
        [SerializeField] private WeaponDataSO handWeapon;
        [SerializeField] private WeaponDataSO initWeapon;
        [SerializeField] private Transform weaponRoot;
        public WeaponDataSO CurrentWeaponData { get; private set; }
        public AbstractPlayerWeapon CurrentEquipWeapon { get; private set; }
        private AnimationTrailTrigger _trailTrigger;

        public event Action<WeaponType> OnWeaponChanged;
        public bool IsCombatLocked { get; private set; }

        // 전투 판정 시스템에서 전투 시작/종료 시 호출한다. 스킬 종료로 해제하지 않는다.
        public void SetCombatLocked(bool locked) => IsCombatLocked = locked;

        public bool TryGetAttack(WeaponAttackType type, out WeaponAttackSelection selection)
        {
            selection = default;
            if (CurrentWeaponData == null) return false;

            WeaponDataSO data = CurrentWeaponData;
            if (!data.TryGetAttack(type, out WeaponAttackDataSO attack)) return false;
            selection = new WeaponAttackSelection(data, data.BaseDamage, attack);
            return true;
        }

        public bool TryChangeWeapon(WeaponDataSO data)
        {
            if (IsCombatLocked) return false;
            data ??= handWeapon;

            // 맨손은 공격 데이터만 장착하고, 별도의 모델은 생성하지 않는다.
            AbstractPlayerWeapon weapon = null;
            if (data.WeaponType != WeaponType.Hand)
            {
                weapon = Instantiate(data.WeaponPrefab, weaponRoot);
                weapon.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                weapon.Initialize(data);
            }

            if (CurrentEquipWeapon != null)
            {
                CurrentEquipWeapon.gameObject.SetActive(false);
                Destroy(CurrentEquipWeapon.gameObject);
            }

            CurrentWeaponData = data;
            CurrentEquipWeapon = weapon;
            if (weapon != null) weapon.gameObject.SetActive(true);
            OnWeaponChanged?.Invoke(data.WeaponType);
            
            if (_trailTrigger !=null && weapon != null) //트레일 트리거가 존재할 때만 할 동작
            {
                WeaponTrail trail = weapon.GetComponentInChildren<WeaponTrail>(true);
                if (trail != null)
                    _trailTrigger.SetWeaponTrail(trail);
            }
            return true;
        }
        
        public void AfterInit()
        {
            _trailTrigger = _owner.GetModule<AnimationTrailTrigger>();
        }

        private void Start()
        {
            TryChangeWeapon(initWeapon);
        }

        public bool TryUnequipWeapon() => TryChangeWeapon(handWeapon);
    }
}
