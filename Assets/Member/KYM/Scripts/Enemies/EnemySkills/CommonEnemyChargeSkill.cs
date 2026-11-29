using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonEnemyChargeSkill : AbstractEnemySkill
    {
        private enum ChargeStage
        {
            Ready,
            Charge,
            Attack
        }
        
        [Header("단계별 애니메이션")]
        [SerializeField] private AnimParamSO prepareAnimParam;
        [Tooltip("한 번 재생하며 종료 이벤트가 오면 현재 위치에서 찌르기로 전환한다.")]
        [SerializeField] private AnimParamSO chargeAnimParam;
        [SerializeField] private AnimParamSO attackAnimParam;
        [SerializeField] private float crossFadeDuration = 0.15f;

        [Header("돌진 설정")]
        [Tooltip("수평 거리가 이 값 이내이면 돌진을 끝내고 찌르기를 시작한다.")]
        [SerializeField, Min(0f)] private float attackDistance = 2f;
        [Tooltip("준비와 돌진 중 타깃을 바라보는 보간 속도이다.")]
        [SerializeField, Min(0.1f)] private float rotateSpeed = 10f;

        private ChargeStage _stage;
        private Transform _target;
        private AgentTrigger _trigger;
        private ISmoothRotateMover _smoothRotate;
        private INavMovement _movement;
        private NavAgentRenderer _navRenderer;
        private OverlapDamageCaster _damageCaster;
        private DamageCalculateModule _damageCalculate;
        private AttackSoundModule _attackSoundModule;
        
        private bool _previousStopped;
        private bool _previousNavigationPaused;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            _smoothRotate = _ownerEnemy.GetModule<ISmoothRotateMover>();
            _movement = _ownerEnemy.GetModule<INavMovement>();
            _navRenderer = _renderer as NavAgentRenderer;
            _damageCaster = GetComponentInChildren<OverlapDamageCaster>();
            _attackSoundModule = _ownerEnemy.GetModule<AttackSoundModule>();
            
            Debug.Assert(_trigger != null, "CommonEnemyChargeSkill은 AgentTrigger가 필요합니다.");
            Debug.Assert(_smoothRotate != null, "CommonEnemyChargeSkill은 ISmoothRotateMover가 필요합니다.");
            Debug.Assert(_movement != null, "CommonEnemyChargeSkill은 INavMovement가 필요합니다.");
            Debug.Assert(_navRenderer != null, "CommonEnemyChargeSkill은 NavAgentRenderer가 필요합니다.");
            Debug.Assert(_damageCaster != null, "CommonEnemyChargeSkill은 damageCaster가 필요합니다!");
            
            _damageCaster.InitCaster(_ownerEnemy);
            _damageCalculate = _ownerEnemy.GetModule<DamageCalculateModule>();
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null) return false;

            Vector3 direction = target.transform.position - _ownerEnemy.transform.position;
            direction.y = 0f;
            return !IsUsing && NormalizedCooldown >= 1f
                && direction.sqrMagnitude <= SkillData.skillRange * SkillData.skillRange;
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _damageCaster.EndDamageCast();
            _target = target.transform;
            _stage = ChargeStage.Ready;
            _previousStopped = _movement.IsStopped;
            _previousNavigationPaused = _navRenderer.NavigationAnimationPaused;
            
            _movement.IsStopped = true;
            _movement.Velocity = Vector3.zero;
            _navRenderer.NavigationAnimationPaused = true;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            _damageCaster.OnHit += HandleHit;
            
            if (!_smoothRotate.BeginSmoothRotate(_target, rotateSpeed, float.PositiveInfinity))
            {
                StopSkill();
                return;
            }
            _renderer.PlayClip(prepareAnimParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0f);
        }

        private void Update()
        {
            if (!IsUsing) return;
            
            if (_target == null || _ownerEnemy.IsDead)
            {
                StopSkill();
                return;
            }

            if (_stage == ChargeStage.Charge)
            {
                Vector3 direction = _target.position - _ownerEnemy.transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude <= attackDistance * attackDistance)
                    BeginAttack();
            }

        }
        
        private void HandleHit(DamageDataContext damage)
        {
            if (_attackSoundModule != null)
                _attackSoundModule.PlayHitSound(SkillData.hitSound, damage.HitPoint);
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            if (_stage == ChargeStage.Ready
                && (state.shortNameHash == prepareAnimParam.ParamHash || state.fullPathHash == prepareAnimParam.ParamHash))
            {
                _stage = ChargeStage.Charge;
                _renderer.PlayClip(chargeAnimParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0f);
            }
            else if (_stage == ChargeStage.Charge
                && (state.shortNameHash == chargeAnimParam.ParamHash || state.fullPathHash == chargeAnimParam.ParamHash))
            {
                BeginAttack();
            }
            else if (_stage == ChargeStage.Attack
                && (state.shortNameHash == attackAnimParam.ParamHash || state.fullPathHash == attackAnimParam.ParamHash))
            {
                StopSkill();
            }
        }

        private void BeginAttack()
        {
            _trigger.OnDamageCastStart += HandleDamageCastStart;
            _trigger.OnDamageCast += HandleDamageCast;
            _trigger.OnDamageCastEnd += HandleDamageCastEnd;
            
            _stage = ChargeStage.Attack;
            _smoothRotate.BeginSmoothRotate(_target, rotateSpeed, 0f);
            _renderer.PlayClip(attackAnimParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0f);
        }

        private bool IsAttackAnimation(AnimationEvent animationEvent)
        {
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            return state.shortNameHash == attackAnimParam.ParamHash
                || state.fullPathHash == attackAnimParam.ParamHash;
        }

        private void HandleDamageCast()
        {
            if (!IsUsing || _stage != ChargeStage.Attack) return;
            _damageCaster.CastDamage(_damageCaster.transform.position, _ownerEnemy.transform.forward,
                _damageCalculate.CreateDamage(SkillData, _ownerEnemy.transform.forward));
        }

        private void HandleDamageCastStart(AnimationEvent animationEvent)
        {
            if (!IsUsing || _stage != ChargeStage.Attack || !IsAttackAnimation(animationEvent)) return;
            _damageCaster.BeginDamageCast(_damageCalculate.CreateDamage(SkillData, _ownerEnemy.transform.forward));
        }

        private void HandleDamageCastEnd(AnimationEvent animationEvent)
        {
            if (IsUsing && _stage == ChargeStage.Attack && IsAttackAnimation(animationEvent))
                _damageCaster.EndDamageCast();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;

            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _trigger.OnDamageCastStart -= HandleDamageCastStart;
            _trigger.OnDamageCast -= HandleDamageCast;
            _trigger.OnDamageCastEnd -= HandleDamageCastEnd;
            _damageCaster.OnHit -= HandleHit;
            
            _damageCaster.EndDamageCast();
            _smoothRotate.CancelSmoothRotate();
            _movement.IsStopped = _previousStopped;
            _navRenderer.NavigationAnimationPaused = _previousNavigationPaused;
            _target = null;
            base.StopSkill();
        }

        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }
    }
}
