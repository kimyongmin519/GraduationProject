using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.Enemies;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.AnimationSystem
{
    public class AnimationTrailTrigger : MonoBehaviour, IModule, IAfterInitModule
    {
        private ModuleOwner _owner;
        private WeaponTrail _currentWeaponTrail;
        private AbstractSkillModule _skillModule;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _skillModule = owner.GetModule<AbstractSkillModule>();
            
            // 고정 무기를 사용하는 에너미를 위해 처음에 일단 이렇게 등록시켜준다.
            if (_owner as AbstractEnemy)
            {
                SetWeaponTrail(
                    owner.GetComponentInChildren<WeaponTrail>(true));
            }
        }

        public void AfterInit()
        {
            if (_skillModule != null)
                _skillModule.OnCurrentSkillEnd += StopTrail;
        }

        private void OnDestroy()
        {
            if (_skillModule is not null)
                _skillModule.OnCurrentSkillEnd -= StopTrail;
        }

        public void SetWeaponTrail(WeaponTrail trail)
        {
            _currentWeaponTrail?.StopTrail();
            _currentWeaponTrail = trail;
        }
        
        public void StartTrail() => _currentWeaponTrail?.StartTrail();
        public void StopTrail() => _currentWeaponTrail?.StopTrail();
    }
}
