using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerRunningAttackSkill : AbstractPlayerSkill
    {
        private IWeaponAttackProvider _attackProvider;
        private WeaponAttackSelection _attack;
        private AttackStepData _step;

        private AgentTrigger _trigger;
        private AbstractDamageCaster _damageCaster;
        private bool _previousManualMove;
        private bool _previousRootMotion;
        private bool _hasDealtDamage;
        
        [Header("임시")]
        [SerializeField] private float staminaAmount;

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _attackProvider = _player.GetModule<IWeaponAttackProvider>();
            _trigger = _player.GetModule<AgentTrigger>();
            _damageCaster = GetComponentInChildren<AbstractDamageCaster>();
            Debug.Assert(_trigger != null, "달리기 공격은 AgentTrigger가 필요합니다.");
            Debug.Assert(_damageCaster != null, "달리기 공격은 DamageCaster가 필요합니다.");
            if (_damageCaster != null)
                _damageCaster.InitCaster(skillModule.Owner);
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return !IsUsing && NormalizedCooldown >= 1f && _attackProvider != null
                && _trigger != null && _damageCaster != null
                && _attackProvider.TryGetAttack(WeaponAttackType.Running, out var attack)
                && _player.StaminaModule.CanUseStamina(staminaAmount);
        }

        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target) || !_player.StaminaModule.TryUseStamina(staminaAmount)) return;
            _attackProvider.TryGetAttack(WeaponAttackType.Running, out _attack);
            _step = _attack.AttackData.AttackSteps[0];
            base.UseSkill(target);
            _previousManualMove = _movement.CanManualMove;
            _previousRootMotion = _renderer.UseRootMotion;
            _hasDealtDamage = false;
            _movement.CanManualMove = false;
            _movement.SetMovementVelocity(Vector3.zero);
            _renderer.UseRootMotion = true;

            // 달리던 방향을 유지하고 애니메이션의 이동량으로 전진한다.
            _trigger.OnDamageCast += HandleDamageCast;
            _trigger.OnAnimationEnd += StopSkill;
            _renderer.PlayWeaponClip(_step.animationParam.ParamHash, 0f, 0.05f);
            
        }

        private void HandleDamageCast()
        {
            if (!IsUsing || _hasDealtDamage) return;
            _hasDealtDamage = true;
            _damageCaster.CastDamage(_damageCaster.transform.position,
                _player.transform.forward, _attack.CreateDamage(_step, _player, _player.transform.forward));
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _trigger.OnDamageCast -= HandleDamageCast;
            _trigger.OnAnimationEnd -= StopSkill;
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
