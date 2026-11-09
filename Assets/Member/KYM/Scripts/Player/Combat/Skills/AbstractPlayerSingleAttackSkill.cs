using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public abstract class AbstractPlayerSingleAttackSkill : AbstractPlayerSkill
    {
        protected abstract WeaponAttackType AttackType { get; }
        private IWeaponAttackProvider _attackProvider;
        private WeaponAttackSelection _attack;
        private AttackStepData _step;

        private AgentTrigger _trigger;
        private OverlapDamageCaster _damageCaster;
        private DamageCalculateModule _damageCalculate;
        private bool _previousManualMove;
        private bool _previousRootMotion;
        
        [Header("임시")]
        [SerializeField, Min(0f)] private float staminaAmount;

        [Header("히트 임팩트")]
        [SerializeField] private PoolItemSO impactVfxItem;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _attackProvider = _player.GetModule<IWeaponAttackProvider>();
            _trigger = _player.GetModule<AgentTrigger>();
            _damageCaster = GetComponentInChildren<OverlapDamageCaster>();
            _damageCaster.InitCaster(_player);
            _damageCalculate = _player.GetModule<DamageCalculateModule>();
            Debug.Assert(_trigger != null, "강공격은 AgentTrigger가 필요합니다.");
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return !IsUsing && NormalizedCooldown >= 1f && _attackProvider != null
                   && _trigger != null && _damageCaster != null
                   && _attackProvider.TryGetAttack(AttackType, out _)
                   && _player.StaminaModule.CanUseStamina(staminaAmount);
        }
        
        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target) || !_player.StaminaModule.TryUseStamina(staminaAmount)) return;
            _attackProvider.TryGetAttack(AttackType, out _attack);
            _step = _attack.AttackData.AttackSteps[0];
            _damageCaster.EndDamageCast();
            base.UseSkill(target);
            _previousManualMove = _movement.CanManualMove;
            _previousRootMotion = _renderer.UseRootMotion;
            _movement.CanManualMove = false;
            _movement.SetMovementVelocity(Vector3.zero);
            _renderer.UseRootMotion = true;

            // 공격 시작 시 마우스 방향을 바라보고 애니메이션의 이동량으로 전진한다.
            Vector3 direction = _player.PlayerInput.GetWorldMousePosition() - _player.transform.position;
            _movement.RotateTo(direction);
            _trigger.OnDamageCastStart += HandleDamageCastStart;
            _trigger.OnDamageCast += HandleDamageCast;
            _trigger.OnDamageCastEnd += HandleDamageCastEnd;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            _damageCaster.OnHit += HandleHit;
            _renderer.PlayWeaponClip(_step.animationParam.ParamHash, normalizedTime: 0f, crossFadeDuration: 0.05f);
            
        }

        private bool IsCurrentStep(AnimationEvent animationEvent)
        {
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            return state.shortNameHash == _step.animationParam.ParamHash
                || state.fullPathHash == _step.animationParam.ParamHash;
        }

        private void HandleHit(DamageData damage)
        {
            if (impactVfxItem == null) return;

            Quaternion rotation = Quaternion.LookRotation(damage.HitNormal);
            _skillModule.CreateChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                impactVfxItem, damage.HitPoint, rotation));
        }

        private void HandleDamageCast()
        {
            if (!IsUsing) return;
            _damageCaster.CastDamage(_damageCaster.transform.position, _player.transform.forward,
                _damageCalculate.CreateDamage(_attack, _step, _player.transform.forward));
        }

        private void HandleDamageCastStart(AnimationEvent animationEvent)
        {
            if (!IsUsing || !IsCurrentStep(animationEvent)) return;
            _damageCaster.BeginDamageCast(_damageCalculate.CreateDamage(_attack, _step, _player.transform.forward));
        }

        private void HandleDamageCastEnd(AnimationEvent animationEvent)
        {
            if (!IsUsing || !IsCurrentStep(animationEvent)) return;
            _damageCaster.EndDamageCast();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (IsCurrentStep(animationEvent)) StopSkill();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _trigger.OnDamageCastStart -= HandleDamageCastStart;
            _trigger.OnDamageCast -= HandleDamageCast;
            _trigger.OnDamageCastEnd -= HandleDamageCastEnd;
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _damageCaster.OnHit -= HandleHit;
            _damageCaster.EndDamageCast();
            _movement.CanManualMove = _previousManualMove;
            _renderer.UseRootMotion = _previousRootMotion;
            base.StopSkill();
        }

        private void OnDisable()
        {
            if (IsUsing)
                StopSkill();
        }
    }
}