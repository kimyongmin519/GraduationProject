using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.StatSystem;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonEnemyChargeSkill : AbstractEnemySkill
    {
        private enum ChargeStage
        {
            Charge,
            Attack
        }
        
        [Header("단계별 애니메이션")]
        [Tooltip("준비 자세와 돌진이 이어지는 애니메이션이다.")]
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
        private AbstractDamageCaster _damageCaster;
        private IStatModule _statModule;
        
        private bool _previousStopped;
        private bool _previousNavigationPaused;

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            _smoothRotate = _ownerEnemy.GetModule<ISmoothRotateMover>();
            _movement = _ownerEnemy.GetModule<INavMovement>();
            _navRenderer = _renderer as NavAgentRenderer;
            _damageCaster = GetComponentInChildren<AbstractDamageCaster>();
            _statModule = _ownerEnemy.GetModule<IStatModule>();
            
            Debug.Assert(_trigger != null, "CommonEnemyChargeSkill은 AgentTrigger가 필요합니다.");
            Debug.Assert(_smoothRotate != null, "CommonEnemyChargeSkill은 ISmoothRotateMover가 필요합니다.");
            Debug.Assert(_movement != null, "CommonEnemyChargeSkill은 INavMovement가 필요합니다.");
            Debug.Assert(_navRenderer != null, "CommonEnemyChargeSkill은 NavAgentRenderer가 필요합니다.");
            Debug.Assert(_damageCaster != null, "CommonEnemyChargeSkill은 damageCaster가 필요합니다!");
            Debug.Assert(_statModule != null, "CommonEnemyChargeSkill은 statModule이 필요합니다!");
            
            _damageCaster.InitCaster(_ownerEnemy);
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
            _target = target.transform;
            _stage = ChargeStage.Charge;
            _previousStopped = _movement.IsStopped;
            _previousNavigationPaused = _navRenderer.NavigationAnimationPaused;
            
            _movement.IsStopped = true;
            _movement.Velocity = Vector3.zero;
            _navRenderer.NavigationAnimationPaused = true;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            
            if (!_smoothRotate.BeginSmoothRotate(_target, rotateSpeed, float.PositiveInfinity))
            {
                StopSkill();
                return;
            }
            _renderer.PlayClip(chargeAnimParam.ParamHash, 0f, crossFadeDuration);
        }

        private void Update()
        {
            if (!IsUsing) return;
            if (_target == null || _ownerEnemy.IsDead)
            {
                StopSkill();
                return;
            }
            if (_stage != ChargeStage.Charge) return;

            Vector3 direction = _target.position - _ownerEnemy.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= attackDistance * attackDistance)
                BeginAttack();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            if (_stage == ChargeStage.Charge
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
            _trigger.OnDamageCast += HandleDamageCast;
            
            _stage = ChargeStage.Attack;
            _smoothRotate.BeginSmoothRotate(_target, rotateSpeed, 0f);
            _renderer.PlayClip(attackAnimParam.ParamHash, 0f, crossFadeDuration);
        }

        private void HandleDamageCast()
        {
            DamageData damage = _statModule.CalculateDamage(SkillData);

            _damageCaster.CastDamage(_damageCaster.transform.position,
                _ownerEnemy.transform.forward, damage);
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;

            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _trigger.OnDamageCast -= HandleDamageCast;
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
