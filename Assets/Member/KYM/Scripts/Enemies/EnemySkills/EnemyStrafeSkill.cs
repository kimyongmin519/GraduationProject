using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class EnemyStrafeSkill : AbstractEnemySkill
    {
        [Header("좌우 이동 애니메이션")]
        [SerializeField] private AnimParamSO leftAnimParam;
        [SerializeField] private AnimParamSO rightAnimParam;
        [SerializeField] private float crossFadeDuration = 0.2f;

        [Header("타깃 추적 회전")]
        [SerializeField] private float rotateSpeed = 10f;

        [Header("이동 방향 장애물 검사")]
        [SerializeField] private LayerMask obstacleLayer;
        [SerializeField, Min(0f)] private float obstacleCheckDistance = 0.3f;

        private readonly RaycastHit[] _obstacleHits = new RaycastHit[8];

        private AgentTrigger _trigger;
        private INavMovement _movement;
        private ISmoothRotateMover _smoothRotate;
        private NavAgentRenderer _navRenderer;
        private AgentSensor _sensor;
        
        private Transform _target;
        private float _strafeDirection;
        private int _currentClipHash;
        private bool _previousStopped;
        private bool _previousNavigationPaused;
        
        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);

            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            _movement = _ownerEnemy.GetModule<INavMovement>();
            _smoothRotate = _ownerEnemy.GetModule<ISmoothRotateMover>();
            _navRenderer = _ownerEnemy.GetModule<NavAgentRenderer>();
            _sensor = _ownerEnemy.GetModule<AgentSensor>();
        }
        
        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null || IsUsing || NormalizedCooldown < 1f)
                return false;

            Vector3 direction = target.transform.position - _ownerEnemy.transform.position;

            direction.y = 0f;

            return direction.sqrMagnitude
                   <= SkillData.skillRange * SkillData.skillRange;
        }

        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target)) return;

            // 제자리 회전이 저장한 정지 상태를 먼저 복구한 뒤 보관한다.
            _movement.CancelTurn();
            _previousStopped = _movement.IsStopped;
            _previousNavigationPaused = _navRenderer.NavigationAnimationPaused;

            base.UseSkill(target);
            _target = target.transform;
            _movement.IsStopped = true;
            _movement.Velocity = Vector3.zero;
            _navRenderer.NavigationAnimationPaused = true;

            if (!_smoothRotate.BeginSmoothRotate(_target, rotateSpeed, float.PositiveInfinity))
            {
                StopSkill();
                return;
            }

            bool moveLeft = Random.Range(0, 2) == 0;
            _strafeDirection = moveLeft ? -1f : 1f;
            _currentClipHash = (moveLeft ? leftAnimParam : rightAnimParam).ParamHash;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;

            if (HasObstacle())
            {
                StopSkill();
                return;
            }

            _renderer.PlayClip(_currentClipHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0f);
        }

        private void Update()
        {
            if (!IsUsing) return;

            if (_ownerEnemy.IsDead)
            {
                StopSkill();
                return;
            }

            if (_target == null || HasObstacle())
                StopSkill();
        }

        private bool HasObstacle()
        {
            Vector3 direction =
                _ownerEnemy.transform.right * _strafeDirection;

            return _sensor.HasObstacle(direction, obstacleCheckDistance);
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (!IsUsing) return;
            
            StopSkill();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;

            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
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
