using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonEnemyMeleeSkill : AbstractEnemySkill
    {
        [Tooltip("재생할 공격 애니메이션 파라미터 목록입니다.")]
        [SerializeField] private AnimParamSO[] attackAnimParams;
        [SerializeField] private float crossFadeDuration = 0.15f;

        [Header("회전 설정")]
        [Tooltip("공격 중 타깃을 추적하며, 애니메이션 이벤트로 회전을 멈추거나 재개합니다.")]
        [SerializeField] private bool isRotationAttack;
        [Min(0.1f)] [SerializeField] private float rotateSpeed = 10f;
        
        private AgentTrigger _trigger;
        private ISmoothRotateMover _smoothRotate;
        private Transform _facingTarget;
        private OverlapDamageCaster _damageCaster;
        private DamageCalculateModule _damageCalculate;
        private AttackSoundModule _attackSoundModule;
        protected virtual SkillDataSO CurrentAttackData => SkillData;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, $"애니메이션 트리거가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
            _damageCaster = GetComponentInChildren<OverlapDamageCaster>();
            Debug.Assert(_damageCaster != null, "CommonEnemyMeleeSkill은 데미지 캐스터를 필요로 합니다!");
            _damageCalculate = _ownerEnemy.GetModule<DamageCalculateModule>();
            Debug.Assert(_damageCalculate != null, "근접 공격은 데미지 계산 모듈이 필요합니다.");
            _attackSoundModule = _ownerEnemy.GetModule<AttackSoundModule>();
                
            if (isRotationAttack)
            {
                _smoothRotate = _ownerEnemy.GetModule<ISmoothRotateMover>();
                Debug.Assert(_trigger != null, $"쓰무스로에티트무버가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
            }
            
            _damageCaster.InitCaster(_ownerEnemy);
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null || !HasValidAttacks())
                return false;

            Vector3 distanceToTarget = target.transform.position - _ownerEnemy.transform.position;
            distanceToTarget.y = 0;

            return NormalizedCooldown >= 1f && distanceToTarget.sqrMagnitude <= SkillData.skillRange * SkillData.skillRange;
        }

        protected virtual bool HasValidAttacks()
        {
            if (attackAnimParams == null || attackAnimParams.Length == 0) return false;
            foreach (AnimParamSO attackParam in attackAnimParams)
                if (attackParam == null) return false;
            return true;
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _facingTarget = isRotationAttack ? target.transform : null;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            _trigger.OnFacingLocked += LockFacing;
            _trigger.OnFacingOn += ResumeFacing;
            _trigger.OnDamageCastStart += HandleDamageCastStart;
            _trigger.OnDamageCastEnd += HandleDamageCastEnd;
            _damageCaster.OnHit += HandleHit;
            
            ResumeFacing();
            
            PlayAttackAnimation(SelectStartingAttackHash());
        }

        protected virtual int SelectStartingAttackHash()
            => attackAnimParams[Random.Range(0, attackAnimParams.Length)].ParamHash;

        protected void PlayAttackAnimation(int hash, bool restart = false)
        {
            _damageCaster.EndDamageCast();
            _renderer.PlayClip(hash, crossFadeDuration: restart ? 0f : crossFadeDuration, normalizedTime: 0f);
        }

        private void HandleDamageCastStart(AnimationEvent animationEvent)
        {
            if (!IsUsing || !IsCurrentAttackEvent(animationEvent)) return;

            DamageDataContext damageDataContext = _damageCalculate.CreateDamage(CurrentAttackData, _ownerEnemy.transform.forward);
            
            Debug.Log(damageDataContext.DamageAmount);
            _damageCaster.BeginDamageCast(damageDataContext);
        }
        
        private void HandleHit(DamageDataContext damage)
        {
            if (_attackSoundModule != null)
                _attackSoundModule.PlayHitSound(CurrentAttackData.hitSound, damage.HitPoint);
        }

        private void HandleDamageCastEnd(AnimationEvent animationEvent)
        {
            if (IsUsing && IsCurrentAttackEvent(animationEvent)) _damageCaster.EndDamageCast();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (IsUsing && IsCurrentAttackEvent(animationEvent)) OnAttackAnimationEnded();
        }

        protected virtual void OnAttackAnimationEnded() => StopSkill();

        protected virtual bool IsCurrentAttackEvent(AnimationEvent animationEvent) => true;

        private void ResumeFacing()
        {
            if (_facingTarget != null)
                _smoothRotate.BeginSmoothRotate(_facingTarget, rotateSpeed, float.PositiveInfinity);
        }

        private void LockFacing()
        {
            if (_facingTarget != null)
                _smoothRotate.BeginSmoothRotate(_facingTarget, rotateSpeed, 0f);
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _damageCaster.EndDamageCast();
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _trigger.OnFacingLocked -= LockFacing;
            _trigger.OnFacingOn -= ResumeFacing;
            _trigger.OnDamageCastStart -= HandleDamageCastStart;
            _trigger.OnDamageCastEnd -= HandleDamageCastEnd;
            _damageCaster.OnHit -= HandleHit;
            
            if (isRotationAttack) _smoothRotate.CancelSmoothRotate();
            _facingTarget = null;
            base.StopSkill();
        }

        protected void OnDisable()
        {
            if (IsUsing) StopSkill();
        }
    }
}
