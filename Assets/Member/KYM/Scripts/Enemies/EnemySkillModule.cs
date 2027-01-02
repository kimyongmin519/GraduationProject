using System;
using System.Collections.Generic;
using System.Linq;
using Member.KYM.Scripts.CombatSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Player;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemySkillModule : AbstractSkillModule, IAfterInitModule
    {
        [SerializeField] private AnimParamSO attackSpeedParam;

        [Header("스탯 관련")]
        [SerializeField] private ActorSubStatSO attackSpeedStat;
        [SerializeField] private ActorSubStatSO cooldownRecoverySpeedStat;
        private ActorSubStatSO _runtimeAttackSpeed;
        private ActorSubStatSO _runtimeCooldownRecoverySpeed;
        public AbstractEnemy Enemy { get; private set; }
        protected override bool CanStartSkill => Enemy != null && !Enemy.IsDead
            && !Enemy.IsStaggered
            && _climbModule?.IsClimbing != true;

        private GameObject _lastTarget;
        private PlayerController _targetPlayer;

        protected override bool CanTarget(GameObject target)
        {
            if (target == null) return true;
            if (_lastTarget != target)
            {
                _lastTarget = target;
                _targetPlayer = target.GetComponentInParent<PlayerController>();
            }
            return _targetPlayer == null || !_targetPlayer.IsClimbing;
        }
        
        private IActorStatModule _statModule;
        private IRenderer _renderer;
        private EnemyClimbModule _climbModule;

        private float _atkSpeed = 1f;

        protected override void InitializeOwner(ModuleOwner owner)
        {
            Enemy = Owner as AbstractEnemy;
            _climbModule = owner.GetModule<EnemyClimbModule>();
            Debug.Assert(Enemy != null, "적의 스킬 모듈은 AbstractEnemy의 자식이어야 합니다.");
            _statModule = Owner.GetModule<IActorStatModule>();
            Debug.Assert(_statModule != null, "스킬 구동을 위한 필수 스탯모듈 누락");
            _renderer = Owner.GetModule<IRenderer>();
        }

        public void AfterInit()
        {
            _runtimeAttackSpeed = _statModule.GetSubStat(attackSpeedStat);
            _runtimeCooldownRecoverySpeed = _statModule.GetSubStat(cooldownRecoverySpeedStat);

            _runtimeAttackSpeed.OnValueChanged += HandleAttackSpeedChange;
            _runtimeCooldownRecoverySpeed.OnValueChanged += HandleCooldownRecoverySpeedChange;

            HandleAttackSpeedChange(_runtimeAttackSpeed, _runtimeAttackSpeed.CurrentValue, 0f);
            HandleCooldownRecoverySpeedChange(_runtimeCooldownRecoverySpeed, _runtimeCooldownRecoverySpeed.CurrentValue, 0f);
        }

        private void OnDestroy()
        {
            if (_runtimeAttackSpeed != null)
                _runtimeAttackSpeed.OnValueChanged -= HandleAttackSpeedChange;
            if (_runtimeCooldownRecoverySpeed != null)
                _runtimeCooldownRecoverySpeed.OnValueChanged -= HandleCooldownRecoverySpeedChange;
        }

        private void HandleCooldownRecoverySpeedChange(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            if (_skillDict == null) return;
            foreach (ISkill skill in _skillDict.Values)
            {
                if (skill is ICooldownRecovery cooldownRecovery)
                    cooldownRecovery.SetCooldownRecoverySpeed(currentValue);
            }
        }

        private void HandleAttackSpeedChange(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            _atkSpeed = currentValue * 0.01f; //플레이어 스킬 모듈과 동일
            _renderer.Animator.SetFloat(attackSpeedParam.ParamHash, _atkSpeed);
        }
    }
}
