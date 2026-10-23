using System;
using System.Collections.Generic;
using System.Linq;
using Member.KYM.Scripts.CombatSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;
using UnityEngine.UIElements;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemySkillModule : MonoBehaviour, IModule, ISkillModule, IAfterInitModule
    {
        [Header("어택 스피드 스탯")]
        [SerializeField] private ActorSubStatSO attackSpeedStat;
        [SerializeField] private AnimParamSO attackSpeedParam;

        [Header("쿨다운 회복 속도 스탯")]
        [SerializeField] private ActorSubStatSO cooldownRecoverySpeedStat;

        public ModuleOwner Owner { get; private set; }
        public AbstractEnemy Enemy { get; private set; }
        public event Action OnCurrentSkillEnd;
        public bool IsUsingSkill => _currentSkill is { IsUsing: true };

        private Dictionary<int, ISkill> _skillDict;
        private ISkill _currentSkill;
        private IActorStatModule _statModule;
        private IRenderer _renderer;

        private float _atkSpeed = 1f;

        public void Initialize(ModuleOwner owner)
        {
            Owner = owner;
            Enemy = Owner as AbstractEnemy;
            Debug.Assert(Enemy != null, "적의 스킬 모듈은 AbstractEnemy의 자식이어야 합니다.");
            _statModule = Owner.GetModule<IActorStatModule>();
            Debug.Assert(_statModule != null, "스킬 구동을 위한 필수 스탯모듈 누락");
            _renderer = Owner.GetModule<IRenderer>();

            _skillDict = GetComponentsInChildren<ISkill>()
                .ToDictionary(skill => skill.SkillData.skillIndex);

            foreach (ISkill skill in _skillDict.Values)
            {
                skill.InitializeSkill(this);
            }
        }

        public void AfterInit()
        {
            /*_atkSpeed = _statModule.SubscribeStat(attackSpeedStat.AssetIndex, HandleAttackSpeedChange
                , attackSpeedStat.BaseValue);
            _renderer.Animator.SetFloat(attackSpeedParam.ParamHash, _atkSpeed);
            if (cooldownRecoverySpeedStat != null)
            {
                float recoverySpeed = _statModule.SubscribeStat(cooldownRecoverySpeedStat.AssetIndex,
                    HandleCooldownRecoverySpeedChange, cooldownRecoverySpeedStat.BaseValue);
                ApplyCooldownRecoverySpeed(recoverySpeed);
            }*/
        }

        private void OnDestroy()
        {
            /*_statModule?.UnSubscribeStat(attackSpeedStat.AssetIndex, HandleAttackSpeedChange);
            if (cooldownRecoverySpeedStat != null)
                _statModule?.UnSubscribeStat(cooldownRecoverySpeedStat.AssetIndex, HandleCooldownRecoverySpeedChange);*/
        }

        /*private void HandleCooldownRecoverySpeedChange(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            ApplyCooldownRecoverySpeed(currentValue);
        }*/

        /*private void ApplyCooldownRecoverySpeed(float speed)
        {
            if (_skillDict == null) return;
            foreach (ISkill skill in _skillDict.Values)
            {
                if (skill is ICooldownRecovery cooldownRecovery)
                    cooldownRecovery.SetCooldownRecoverySpeed(speed);
            }
        }*/

        /*private void HandleAttackSpeedChange(StatSO stat, float currentValue, float prevValue)
        {
            _atkSpeed = currentValue;
            _renderer.Animator.SetFloat(attackSpeedParam.ParamHash, _atkSpeed);
        }*/

        public bool CanUseAnySkill(GameObject target = null)
        {
            if (_skillDict == null) return false;

            foreach (int skillIndex in _skillDict.Keys)
            {
                if (CanUseSkill(skillIndex, target)) return true;
            }

            return false;
        }

        public bool CanUseSkill(int skillIndex, GameObject target = null)
        {
            if (_skillDict == null || Enemy == null || Enemy.IsDead) return false;
            if (_currentSkill is { IsUsing: true })
                return false;

            if(_skillDict.TryGetValue(skillIndex, out ISkill skill))
                return skill.CanUseSkill(target);

            return false;
        }

        public void UseSkill(int skillIndex, GameObject target = null)
        {
            if (!CanUseSkill(skillIndex, target)) return;
            if (_skillDict.TryGetValue(skillIndex, out ISkill skill))
            {
                if (_currentSkill != null)
                    _currentSkill.OnSkillEnd -= InvokeSkillEnd;

                _currentSkill = skill;
                _currentSkill.OnSkillEnd += InvokeSkillEnd;
                skill.UseSkill(target);
            }
        }

        public void InvokeSkillEnd()
        {
            if (_currentSkill == null) return;
            _currentSkill.OnSkillEnd -= InvokeSkillEnd;
            _currentSkill = null;
            OnCurrentSkillEnd?.Invoke();
        }

        public void StopSkillIfNotFinished()
        {
            if (_currentSkill != null)
            {
                _currentSkill.StopSkill();
                _currentSkill = null;
            }
        }
    }
}
