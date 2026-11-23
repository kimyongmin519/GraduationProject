using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using UnityEngine;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    public class NavMovement : MonoBehaviour, IModule, INavMovement, IKnockbackable, ISmoothRotateMover, IVerticalRootMotionMover
    {
        public NavMeshAgent NavAgent { get; private set; }
        private EnemyDataSO _enemyData;
        public float StopDistance => _enemyData.StopDistance;

        private VerticalMovementMode _verticalMovementMode;

        public VerticalMovementMode VerticalMode => _verticalMovementMode;
        public bool UseVerticalRootMotion => _verticalMovementMode == VerticalMovementMode.RootMotion;
        private bool _verticalResumePosition;
        private bool _verticalResumeRotation;
        private bool _verticalResumeStopped;

        private Vector3 _knockbackVelocity;
        private float _knockbackRemaining;
        private bool _resumeStopped;
        public bool IsKnockbackActive => _knockbackRemaining > 0f;
        private bool CanUseAgent => NavAgent != null && NavAgent.isActiveAndEnabled && NavAgent.isOnNavMesh;
        private Transform _turnTarget;
        private float _turnTolerance;
        private bool _turnResumeStopped;
        private bool _turnResumeRotation;
        public bool IsTurning { get; private set; }

        //중력 관련
        [SerializeField, Min(0f)] private float fallGravity = 9.8f;

        private float _fallVelocity;

        private bool IsControllingVerticalMovement =>
            _verticalMovementMode != VerticalMovementMode.Normal;

        public float RemainingTurnAngle
        {
            get
            {
                if (_turnTarget == null || NavAgent == null) return 0f;
                Vector3 direction = _turnTarget.position - NavAgent.transform.position;
                direction.y = 0f;
                return direction.sqrMagnitude < Mathf.Epsilon ? 0f
                    : Vector3.SignedAngle(NavAgent.transform.forward, direction, Vector3.up);
            }
        }

        public bool BeginTurn(Transform target, float tolerance)
        {
            if (IsControllingVerticalMovement) return false;

            if (!isActiveAndEnabled || !CanUseAgent || IsKnockbackActive || target == null) return false;
            CancelSmoothRotate();
            CancelTurn();
            _turnTarget = target;
            _turnTolerance = Mathf.Clamp(tolerance, 0.1f, 45f);
            _turnResumeStopped = NavAgent.isStopped;
            _turnResumeRotation = NavAgent.updateRotation;
            IsTurning = true;
            NavAgent.isStopped = true;
            NavAgent.updateRotation = false;
            NavAgent.velocity = Vector3.zero;
            if (Mathf.Abs(RemainingTurnAngle) <= _turnTolerance) CancelTurn();
            return true;
        }

        public void ApplyTurnRotation(float angle)
        {
            if (!IsTurning || !CanUseAgent || _turnTarget == null) return;
            float remaining = RemainingTurnAngle;
            float step = Mathf.Min(Mathf.Abs(angle), Mathf.Abs(remaining));
            NavAgent.transform.Rotate(Vector3.up, Mathf.Sign(remaining) * step, Space.World);
            if (Mathf.Abs(RemainingTurnAngle) <= _turnTolerance) CancelTurn();
        }

        public void CancelTurn()
        {
            if (!IsTurning) return;
            if (CanUseAgent)
            {
                NavAgent.isStopped = _turnResumeStopped;
            }
            if (NavAgent != null) NavAgent.updateRotation = _turnResumeRotation;
            IsTurning = false;
            _turnTarget = null;
        }

        public void ApplyKnockback(Vector3 direction, float speed, float duration)
        {
            if (IsControllingVerticalMovement) return;

            direction.y = 0f;
            if (!isActiveAndEnabled || !CanUseAgent || direction.sqrMagnitude < Mathf.Epsilon
                || speed <= 0f || duration <= 0f) return;
            CancelSmoothRotate();
            CancelTurn();
            if (!IsKnockbackActive) _resumeStopped = NavAgent.isStopped;
            _knockbackVelocity = direction.normalized * speed;
            _knockbackRemaining = duration;
            NavAgent.isStopped = true;
            NavAgent.velocity = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (_verticalMovementMode == VerticalMovementMode.Falling)
            {
                UpdateFalling();
                return;
            }

            if (UseVerticalRootMotion) return;

            UpdateSmoothRotate();
            
            if (IsTurning)
            {
                if (!CanUseAgent || _turnTarget == null) CancelTurn();
                else
                {
                    NavAgent.isStopped = true;
                    NavAgent.updateRotation = false;
                    if (Mathf.Abs(RemainingTurnAngle) <= _turnTolerance) CancelTurn();
                }
            }
            if (!IsKnockbackActive) return;
            if (!CanUseAgent)
            {
                EndKnockback();
                return;
            }
            NavAgent.isStopped = true;
            NavAgent.Move(_knockbackVelocity * Mathf.Min(Time.deltaTime, _knockbackRemaining));
            // updatePosition이 꺼진 루트 모션 설정에서도 위치를 동기화한다.
            NavAgent.transform.position = NavAgent.nextPosition;
            if (_knockbackRemaining <= Time.deltaTime)
                EndKnockback();
            else
                _knockbackRemaining -= Time.deltaTime;
        }

        private void OnDisable()
        {
            if (IsControllingVerticalMovement)
                EndVerticalMovement();

            CancelSmoothRotate();
            CancelTurn();
            if (IsKnockbackActive) EndKnockback();
        }

        private void EndKnockback()
        {
            if (CanUseAgent) NavAgent.isStopped = _resumeStopped;
            _knockbackRemaining = 0f;
            _knockbackVelocity = Vector3.zero;
        }

        public void SetVerticalRootMotion(bool active)
        {
            if (UseVerticalRootMotion == active) return;

            if (active)
            {
                if (!CanUseAgent) return;

                CancelSmoothRotate();
                CancelTurn();

                if (IsKnockbackActive)
                    EndKnockback();

                if (_verticalMovementMode == VerticalMovementMode.Normal)
                {
                    _verticalResumePosition = NavAgent.updatePosition;
                    _verticalResumeRotation = NavAgent.updateRotation;
                    _verticalResumeStopped = NavAgent.isStopped;
                }

                NavAgent.isStopped = true;
                NavAgent.velocity = Vector3.zero;
                NavAgent.updatePosition = false;
                NavAgent.updateRotation = false;

                _fallVelocity = 0f;
                _verticalMovementMode = VerticalMovementMode.RootMotion;
            }
            else
            {
                _fallVelocity = 0f;
                _verticalMovementMode = VerticalMovementMode.Falling;

                if (CanUseAgent
                    && NavAgent.transform.position.y <= NavAgent.nextPosition.y)
                    EndVerticalMovement();
            }
        }

        private void EndVerticalMovement()
        {
            if (CanUseAgent)
            {
                NavAgent.Warp(NavAgent.nextPosition);
                NavAgent.isStopped = _verticalResumeStopped;
            }

            NavAgent.updatePosition = _verticalResumePosition;
            NavAgent.updateRotation = _verticalResumeRotation;

            _fallVelocity = 0f;
            _verticalMovementMode = VerticalMovementMode.Normal;
        }

        private void UpdateFalling()
        {
            if (!CanUseAgent) return;

            _fallVelocity -= fallGravity * Time.deltaTime;

            Vector3 position = NavAgent.transform.position;
            float groundHeight = NavAgent.nextPosition.y;

            position.y += _fallVelocity * Time.deltaTime;

            if (position.y <= groundHeight)
            {
                position.y = groundHeight;
                NavAgent.transform.position = position;

                EndVerticalMovement();
                return;
            }

            NavAgent.transform.position = position;
        }

        public void ApplyVerticalRootMotion(Vector3 deltaPosition)
        {
            if (_verticalMovementMode == VerticalMovementMode.Normal || !CanUseAgent)
                return;

            Vector3 position = NavAgent.transform.position;

            if (_verticalMovementMode == VerticalMovementMode.RootMotion)
                position.y += deltaPosition.y;

            Vector3 horizontalDelta = new(deltaPosition.x, 0f, deltaPosition.z);

            NavAgent.Move(horizontalDelta);

            position.x = NavAgent.nextPosition.x;
            position.z = NavAgent.nextPosition.z;

            NavAgent.transform.position = position;
        }

        public Vector3 Velocity
        {
            get => NavAgent != null ? NavAgent.velocity : Vector3.zero;
            set
            {
                if (NavAgent != null && !IsControllingVerticalMovement
                    && !IsKnockbackActive && !IsTurning)
                    NavAgent.velocity = value;
            }
        }

        public float Speed
        {
            get => NavAgent != null ? NavAgent.speed : 0f;
            set
            {
                if(NavAgent != null)
                    NavAgent.speed = value;
            }
        }

        public bool IsStopped
        {
            get => NavAgent != null && NavAgent.isStopped;
            set
            {
                if(NavAgent != null)
                {
                    if (IsControllingVerticalMovement) _verticalResumeStopped = value;
                    else if (IsTurning) _turnResumeStopped = value;
                    else if (IsKnockbackActive) _resumeStopped = value;
                    else NavAgent.isStopped = value;
                }
            }
        }
        public bool IsArrived
            => NavAgent != null
                && (!NavAgent.pathPending && NavAgent.remainingDistance <= StopDistance);

        public void Initialize(ModuleOwner owner)
        {
            NavAgent = owner.GetComponent<NavMeshAgent>();
            Debug.Assert(NavAgent != null, $"NavMovement는 반드시 owner NavMeshAgent가 있어야 합니다. {gameObject.name}");
            _enemyData = ((AbstractEnemy)owner).EnemyData;
            NavAgent.stoppingDistance = StopDistance;
        }

        public void SetDestination(Vector3 destination)
        {
            NavAgent.SetDestination(destination);
        }

        #region ISmoothRotateMover 로직
        
        private Transform _smoothTarget;
        private float _smoothRotateSpeed;
        private float _smoothEndTime;
        private bool _smoothResumeRotation;

        public bool IsSmoothRotating { get; private set; }

        public bool BeginSmoothRotate(Transform target, float rotateSpeed, float duration)
        {
            if (IsControllingVerticalMovement) return false;

            if (!isActiveAndEnabled || !CanUseAgent || IsKnockbackActive
                || target == null || rotateSpeed <= 0f || duration < 0f)
                return false;

            CancelTurn();
            CancelSmoothRotate();

            _smoothTarget = target;
            _smoothRotateSpeed = rotateSpeed;
            _smoothEndTime = Time.time + duration;

            _smoothResumeRotation = NavAgent.updateRotation;
            NavAgent.updateRotation = false;
            IsSmoothRotating = true;

            return true;
        }

        private void UpdateSmoothRotate()
        {
            if (!IsSmoothRotating) return;

            if (!CanUseAgent || IsKnockbackActive)
            {
                CancelSmoothRotate();
                return;
            }

            NavAgent.updateRotation = false;

            // 추적 시간이 끝나면 현재 방향을 유지하며 자동 회전과 루트 회전은 계속 막는다.
            if (Time.time >= _smoothEndTime || _smoothTarget == null) return;

            Transform agentTransform = NavAgent.transform;
            Vector3 direction = _smoothTarget.position - agentTransform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < Mathf.Epsilon) return;

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            agentTransform.rotation = Quaternion.Lerp(
                agentTransform.rotation, targetRotation, _smoothRotateSpeed * Time.deltaTime);
        }

        public void CancelSmoothRotate()
        {
            if (!IsSmoothRotating) return;

            if (NavAgent != null)
                NavAgent.updateRotation = _smoothResumeRotation;

            IsSmoothRotating = false;
            _smoothTarget = null;
        }

        #endregion
    }
}
