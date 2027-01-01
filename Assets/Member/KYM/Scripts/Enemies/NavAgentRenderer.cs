using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using Member.KYM.Scripts.CombatSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    //이 코드가 필요한건 아닌데 대부분 세트로 들어가서 리콰이어
    [RequireComponent(typeof(AgentTrigger), typeof(AnimationTrailTrigger), typeof(AnimationSoundModule))]
    public class NavAgentRenderer : AgentRenderer, IAfterInitModule
    {
        [SerializeField] private AnimParamSO moveSpeedMultiplierParam;
        [SerializeField] private ActorSubStatSO moveSpeedStat;
        private ActorSubStatSO _runtimeMoveSpeed;

        [Header("NavAgent의 position및 rotation 제어여부")]
        [SerializeField] private bool updateRotation;
        [SerializeField] private bool updatePosition;

        [Header("NavAgent의 회전을 무시하고 강제로 회전시키기")]
        [SerializeField] private bool forceRotation;
        [SerializeField] private float forceRotationSpeed;

        [Header("제자리 회전 애니메이션")]
        [SerializeField] private AnimParamSO turnLeft90Param;
        [SerializeField] private AnimParamSO turnRight90Param;
        [SerializeField] private AnimParamSO turnLeft180Param;
        [SerializeField] private AnimParamSO turnRight180Param;
        [SerializeField] private AnimParamSO turnEndParam;
        [SerializeField, Min(0f)] private float turnCrossFadeDuration = 0.1f;
        [SerializeField, Range(90f, 180f)] private float largeTurnAngle = 135f;
        private int _turnClipHash;
        private float _turnClipStartTime;
        private float _turnClipDirection;
        private bool _turnClipEnded;
        private AgentTrigger _trigger;


        public bool HasTurnAnimations => turnLeft90Param != null && turnRight90Param != null
            && turnLeft180Param != null && turnRight180Param != null && turnEndParam != null
            && _trigger != null && Animator != null && Animator.HasState(0, turnLeft90Param.ParamHash)
            && Animator.HasState(0, turnRight90Param.ParamHash)
            && Animator.HasState(0, turnLeft180Param.ParamHash)
            && Animator.HasState(0, turnRight180Param.ParamHash)
            && Animator.HasState(0, turnEndParam.ParamHash);

        private INavMovement _navMovement;
        private IKnockbackable _knockback;
        private IVerticalRootMotionMover _verticalMover;
        private NavMeshAgent _navAgent;
        private IActorStatModule _statModule;

        private Vector2 _velocity;
        private Vector2 _smoothDeltaPosition;
        private float _moveSpeedMultiplier;

        public bool NavigationAnimationPaused { get; set; }

        protected bool IsControllingVerticalMovement =>
            _verticalMover != null && _verticalMover.VerticalMode != VerticalMovementMode.Normal;

        public bool UpdateRotationByAnimator
        {
            get => !updateRotation;
            set
            {
                updateRotation = !value;
                if (_navAgent != null)
                {
                    _navAgent.updateRotation = updateRotation;
                }
            }
        }

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _navMovement = owner.GetModule<INavMovement>();
            _knockback = owner.GetModule<IKnockbackable>();
            _verticalMover = owner.GetModule<IVerticalRootMotionMover>();
            _trigger = owner.GetModule<AgentTrigger>();
            Debug.Assert(_navMovement != null, "NavAgentRenderer는 INavMovement가 필요합니다.");
            _statModule = owner.GetModule<IActorStatModule>();
            Debug.Assert(_statModule != null, "NavAgentRenderer는 IActorStatModule 필요합니다.");
        }

        public void AfterInit()
        {
            if (_trigger != null) _trigger.OnAnimationEnd += HandleTurnAnimationEnd;
            _navAgent = _navMovement.NavAgent;
            _navAgent.updatePosition = updatePosition;
            _navAgent.updateRotation = updateRotation;

            _runtimeMoveSpeed = _statModule.GetSubStat(moveSpeedStat);
            _runtimeMoveSpeed.OnValueChanged += HandleSpeedMultiplierChange;
            HandleSpeedMultiplierChange(_runtimeMoveSpeed, _runtimeMoveSpeed.CurrentValue, 0f);
        }

        private void OnDestroy()
        {
            if (_trigger != null)
                _trigger.OnAnimationEnd -= HandleTurnAnimationEnd;
            if (_runtimeMoveSpeed != null)
                _runtimeMoveSpeed.OnValueChanged -= HandleSpeedMultiplierChange;
        }

        private void HandleSpeedMultiplierChange(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            _moveSpeedMultiplier = currentValue;
            _navAgent.speed = currentValue;
            Animator.SetFloat(moveSpeedMultiplierParam.ParamHash, _moveSpeedMultiplier);
        }

        protected override void ApplyRootMotion()
        {
            if (IsControllingVerticalMovement)
            {
                Vector3 deltaPosition = Animator.deltaPosition;

                if (IsFinite(deltaPosition))
                    _verticalMover.ApplyVerticalRootMotion(deltaPosition);

                return;
            }

            if (!isActiveAndEnabled || _navAgent == null || !_navAgent.isActiveAndEnabled
                || !_navAgent.isOnNavMesh || _knockback is { IsKnockbackActive: true }) return;
            if (_navMovement.IsTurning)
            {
                AnimatorStateInfo state = Animator.IsInTransition(0)
                    ? Animator.GetNextAnimatorStateInfo(0) : Animator.GetCurrentAnimatorStateInfo(0);
                if (_turnClipHash != 0 && state.shortNameHash == _turnClipHash)
                    _navMovement.ApplyTurnRotation(Mathf.DeltaAngle(0f, Animator.deltaRotation.eulerAngles.y));
                return;
            }
            // 회전이 끝난 프레임의 잔여 루트 회전은 적용하지 않는다.
            if (_turnClipHash != 0) return;

            Vector3 rootPosition = Animator.rootPosition;
            rootPosition.y = _navAgent.nextPosition.y; //다음 좌표의 y값을 가져온다.
            if (!IsFinite(rootPosition)) return;

            if (NavMesh.SamplePosition(rootPosition, out NavMeshHit hit, 0.5f, NavMesh.AllAreas))
            {
                _navAgent.nextPosition = hit.position;
                _owner.transform.position = hit.position;
            }

            if ((_navMovement as ISmoothRotateMover)?.IsSmoothRotating != true
                && (UpdateRotationByAnimator || NavigationAnimationPaused))
            {
                Quaternion rotation = Animator.rootRotation;
                if (IsFinite(rotation.x) && IsFinite(rotation.y) && IsFinite(rotation.z) && IsFinite(rotation.w))
                    _owner.transform.rotation = rotation;
            }
        }

        protected virtual void Update()
        {
            if (IsControllingVerticalMovement)
            {
                ResetVelocity();
                return;
            }

            // 페이즈 전환 중에는 추격 보정만 멈추고 OnAnimatorMove의 루트 모션은 유지한다.
            if (NavigationAnimationPaused)
            {
                ResetVelocity();
                return;
            }
            if (_navMovement != null && _navMovement.IsTurning)
            {
                UpdateTurnAnimation();
                return;
            }
            EndTurnAnimation();
            if (_knockback is { IsKnockbackActive: true })
            {
                _smoothDeltaPosition = Vector2.zero;
                _velocity = Vector2.zero;
                return;
            }
            SynchronizeAnimatorAndNavAgent();
            ForceRotationControl();
        }

        private void UpdateTurnAnimation()
        {
            float angle = _navMovement.RemainingTurnAngle;
            float direction = Mathf.Sign(angle);
            if (_turnClipHash != 0 && !_turnClipEnded
                && (direction == _turnClipDirection || Time.time - _turnClipStartTime < turnCrossFadeDuration)) return;

            bool largeTurn = Mathf.Abs(angle) >= largeTurnAngle;
            AnimParamSO clip = angle < 0f
                ? (largeTurn ? turnLeft180Param : turnLeft90Param)
                : (largeTurn ? turnRight180Param : turnRight90Param);
            _turnClipHash = clip.ParamHash;
            _turnClipDirection = direction;
            _turnClipStartTime = Time.time;
            _turnClipEnded = false;
            base.PlayClip(_turnClipHash, crossFadeDuration: turnCrossFadeDuration, normalizedTime: 0f);
        }

        private void HandleTurnAnimationEnd()
        {
            if (!isActiveAndEnabled || !_navMovement.IsTurning || _turnClipHash == 0
                || Animator.IsInTransition(0)) return;
            if (Animator.GetCurrentAnimatorStateInfo(0).shortNameHash == _turnClipHash)
                _turnClipEnded = true;
        }

        private void EndTurnAnimation()
        {
            if (_turnClipHash == 0) return;
            AnimatorStateInfo state = Animator.IsInTransition(0)
                ? Animator.GetNextAnimatorStateInfo(0) : Animator.GetCurrentAnimatorStateInfo(0);
            if (state.shortNameHash == _turnClipHash && turnEndParam != null)
                base.PlayClip(turnEndParam.ParamHash, crossFadeDuration: turnCrossFadeDuration, normalizedTime: 0f);
            _turnClipHash = 0;
            _turnClipEnded = false;
            _smoothDeltaPosition = Vector2.zero;
        }

        public override void PlayClip(int clipHash, float crossFadeDuration,float normalizedTime, int layerIndex = 0)
        {
            // 공격·피격 등 새 동작은 회전을 중단하고 그 애니메이션을 우선한다.
            _navMovement?.CancelTurn();
            _turnClipHash = 0;
            _turnClipEnded = false;
            base.PlayClip(clipHash, crossFadeDuration: crossFadeDuration, normalizedTime: normalizedTime, layerIndex: layerIndex);
        }

        private void OnDisable()
        {
            _navMovement?.CancelTurn();
            if (Animator != null) EndTurnAnimation();
            _smoothDeltaPosition = Vector2.zero;
            _velocity = Vector2.zero;
        }

        private void SynchronizeAnimatorAndNavAgent()
        {
            if (_navAgent == null || !_navAgent.isActiveAndEnabled || !_navAgent.isOnNavMesh) return;

            float deltaTime = Time.deltaTime;
            // 일시정지나 Animator 갱신 프레임에서 0으로 나눠 Speed에 NaN이 들어가는 것을 막는다.
            if (!IsFinite(deltaTime) || deltaTime <= 0f)
            {
                ResetVelocity();
                return;
            }

            Vector3 worldDeltaPosition = _navAgent.nextPosition - _owner.transform.position;
            worldDeltaPosition.y = 0; //y축은 자동 보정을 따라갈거라 냅두고
            if (!IsFinite(worldDeltaPosition))
            {
                ResetVelocity();
                return;
            }

            float dx = Vector3.Dot(_owner.transform.right, worldDeltaPosition);
            float dy = Vector3.Dot(_owner.transform.forward, worldDeltaPosition);

            Vector2 deltaPosition = new Vector2(dx, dy);
            float smooth = Mathf.Min(1, deltaTime / 0.1f);

            _smoothDeltaPosition = Vector2.Lerp(_smoothDeltaPosition, deltaPosition, smooth);

            if (!IsFinite(_smoothDeltaPosition.x) || !IsFinite(_smoothDeltaPosition.y))
            {
                ResetVelocity();
                return;
            }
            _velocity = CalculateVelocity(_smoothDeltaPosition, deltaTime,
                _navAgent.remainingDistance, _navMovement.StopDistance);

            float deltaMagnitude = worldDeltaPosition.magnitude;
            if (deltaMagnitude > _navAgent.radius * 0.5f && IsFinite(Animator.rootPosition))
            {
                _owner.transform.position = Vector3.Lerp(Animator.rootPosition, _navAgent.nextPosition, smooth);
            }
        }

        private static Vector2 CalculateVelocity(Vector2 deltaPosition, float deltaTime, float remainingDistance, float stoppingDistance)
        {
            if (!IsFinite(deltaTime) || deltaTime <= 0f) return Vector2.zero;
            Vector2 velocity = deltaPosition / deltaTime;
            if (!IsFinite(velocity.x) || !IsFinite(velocity.y) || !IsFinite(velocity.magnitude))
                return Vector2.zero;
            if (remainingDistance <= stoppingDistance)
            {
                // 정지 거리가 0인 에이전트도 도착 시 0/0 계산 없이 멈춘다.
                float factor = stoppingDistance > 0f ? Mathf.Clamp01(remainingDistance / stoppingDistance) : 0f;
                velocity *= factor;
            }
            return velocity;
        }

        private void ResetVelocity()
        {
            _smoothDeltaPosition = Vector2.zero;
            _velocity = Vector2.zero;
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private static bool IsFinite(Vector3 value) => IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);

        private void ForceRotationControl()
        {
            if ((_navMovement as ISmoothRotateMover)?.IsSmoothRotating == true) return;
            if(!forceRotation || _navAgent == null || !_navAgent.isOnNavMesh || _navMovement.IsArrived)
                return;

            Vector3 desiredDirection = _navAgent.steeringTarget - _owner.transform.position; //다음 바라보는 지점
            if (!IsFinite(desiredDirection)) return;
            if (desiredDirection.sqrMagnitude < 0.01f) return; //완전 정지상태에 가깝다면 회전안함.

            desiredDirection.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(desiredDirection.normalized);
            _owner.transform.rotation = Quaternion.RotateTowards(
                _owner.transform.rotation, targetRotation, forceRotationSpeed * Time.deltaTime);
        }
    }
}
