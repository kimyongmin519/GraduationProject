using System.Threading;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using Member.PJM.Scripts.Combat;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerRunningAttackSkill : AbstractPlayerSkill
    {
        protected WeaponAttackType AttackType => WeaponAttackType.Running;
        private IWeaponAttackProvider _attackProvider;
        private AttackStepData _step;
        
        private AgentTrigger _trigger;
        private PlayerAttackHandler _attackHandler;
        private DamageCalculateModule _damageCalculate;
        private AttackSoundModule _attackSoundModule;
        private OverlapValidCaster _validCaster;
        
        private bool _previousManualMove;
        private bool _previousRootMotion;

        private CancellationTokenSource _runningToken;
                

        #region 임시

        [Header("임시")]
        [SerializeField, Min(0f)] private float staminaAmount;

        [Header("히트 임팩트")]
        [SerializeField] private PoolItemSO impactVfxItem;

        #endregion

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _attackProvider = _player.GetModule<IWeaponAttackProvider>();
            _trigger = _player.GetModule<AgentTrigger>();
            _attackHandler = _player.GetModule<PlayerAttackHandler>();
            _damageCalculate = _player.GetModule<DamageCalculateModule>();
            _attackSoundModule = _player.GetModule<AttackSoundModule>();
            _validCaster = GetComponentInChildren<OverlapValidCaster>();
            Debug.Assert(_trigger != null, "강공격은 AgentTrigger가 필요합니다.");
        }
        
        public override bool CanUseSkill(GameObject target = null)
        {
            return !IsUsing && NormalizedCooldown >= 1f && _attackProvider != null
                   && _trigger != null && _attackHandler != null
                   && _attackProvider.TryGetAttack(AttackType, out _)
                   && _player.StaminaModule.CanUseStamina(staminaAmount);
        }
        
        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target) || !_player.StaminaModule.TryUseStamina(staminaAmount)) return;
            _attackProvider.TryGetAttack(AttackType, out WeaponAttackSelection attack);
            _step = attack.AttackData.AttackSteps[0];
            _attackHandler.ClearAttack();
            base.UseSkill(target);
            _previousManualMove = _movement.CanManualMove;
            _previousRootMotion = _renderer.UseRootMotion;
            _movement.CanManualMove = false;
            _movement.SetMovementVelocity(Vector3.zero);
            _renderer.UseRootMotion = true;

            // 공격 시작 시 락온 대상을 우선 바라보고 애니메이션의 이동량으로 전진한다.
            FaceAttackDirection();
            DamageDataContext damage = _damageCalculate.CreateDamage(attack, _step, _player.transform.forward);
            damage.AttackType = AttackType;
            _attackHandler.SetDamageData(damage);
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            _attackHandler.OnHit += HandleHit;
            _renderer.PlayWeaponClip(_step.animationParam.ParamHash, normalizedTime: 0f, crossFadeDuration: 0.05f);

            _runningToken = new CancellationTokenSource();
            var linkedToken =
                CancellationTokenSource.CreateLinkedTokenSource(_runningToken.Token, destroyCancellationToken).Token;

            DirectRunningAttackAsync(linkedToken);
        }

        private async void DirectRunningAttackAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    _validCaster.CastOverlap(_validCaster.transform.position, _validCaster.transform.rotation, true);

                    // 다음 프레임까지 대기 (토큰이 취소되면 OperationCanceledException 발생)
                    await Awaitable.NextFrameAsync(token);
                }
            }
            catch (System.OperationCanceledException)
            {
                
            }
        }
        
        private void HandleHit(DamageDataContext damage)
        {
            if (_attackSoundModule != null)
                _attackSoundModule.PlayHitSound(_step.hitSound, damage.HitPoint);
            
            if (impactVfxItem == null)
            {
                Quaternion rotation = Quaternion.LookRotation(damage.HitNormal);
                _skillModule.CreateChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                    impactVfxItem, damage.HitPoint, rotation));
            }

        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            StopSkill();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _attackHandler.OnHit -= HandleHit;
            _attackHandler.ClearAttack();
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
