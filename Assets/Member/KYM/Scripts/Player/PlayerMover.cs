using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Player.Combat;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Player
{


    public class PlayerMover : MonoBehaviour, IModule, IControlMovement, IAfterInitModule, IKnockbackable, IVerticalRootMotionMover
    {
        [SerializeField] private ActorSubStatSO moveSpeedStat;
        [SerializeField] private float gravity = -9.8f;

        #region stats

        private ActorSubStatSO _runtimeMoveSpeed;

        #endregion

        private Vector3 _velocity;
        private float _verticalVelocity;
        private Vector3 _movementDirection;
        private Transform _movementCamera;
        private CharacterController _characterController;
        private float _originalColliderHeight;
        private Vector3 _originalColliderCenter;
        private ModuleOwner _owner;
        private VfxModule _vfxModule;
        private AgentLimbTrailModule _limbTrails;
        private IActorStatModule _statModule; //스탯 모듈
        private Vector3 _autoVelocity;
        private float _moveSpeed; //변수 이름
        private PlayerRenderer _renderer;
        private PlayerController _player;
        private PlayerCombatModule _combat;
        private PlayerLockOnModule _lockOn;
        private Vector3 _knockbackVelocity;
        private float _knockbackRemaining;
        
        private PlayerClimbModule _climbModule;
        public bool IsKnockbackActive => _knockbackRemaining > 0f;

        private void OnDisable()
        {
            _knockbackRemaining = 0f;
            _knockbackVelocity = Vector3.zero;
            
            EndHitDistanceCorrection();
        }


        private bool HasLockOnTarget => _lockOn != null && _lockOn.IsLockedOn;
        public bool IsCombatLocomotion => ((_combat != null && _combat.IsInCombat) || HasLockOnTarget)
            && _player != null && _player.IsLocomotionState && CanManualMove;
        private bool IsInputDirectedRun => _player != null && _player.IsRunning && CanManualMove;
        private bool ShouldFaceTarget => IsCombatLocomotion && HasLockOnTarget;
        private bool ShouldFaceMouse => IsCombatLocomotion && !IsInputDirectedRun && !HasLockOnTarget;
        private bool InputDirForRootMotion => ShouldFaceTarget || ShouldFaceMouse || IsInputDirectedRun;
        public Vector3 WorldMovementDirection
        {
            get
            {
                if (HasLockOnTarget && IsInputDirectedRun && _movementDirection.sqrMagnitude > 0f)
                {
                    Vector3 direction = _lockOn.Target.transform.position - _owner.transform.position;
                    direction.y = 0f;
                    return direction.normalized;
                }

                // 실제 출력 카메라를 기준으로 계산하여 시네머신 블렌딩 중 회전도 반영한다.
                Vector3 forward = _movementCamera.forward;
                forward.y = 0f;
                if (forward.sqrMagnitude < 0.0001f)
                {
                    forward = _movementCamera.up;
                    forward.y = 0f;
                }
                forward.Normalize();
                Vector3 right = Vector3.Cross(Vector3.up, forward);
                return right * _movementDirection.x + forward * _movementDirection.z;
            }
        }
        public Vector3 LocalMovementDirection => _owner.transform.InverseTransformDirection(WorldMovementDirection);

        public void UpdateMovementFacing()
        {
            // 등반 중에는 사다리 방향을 유지하고 전투 모드의 마우스 회전을 건너뛴다.
            if (_player.IsClimbing)
            {
                RotateTo(-_climbModule.CurrentLadder.transform.forward);
                return;
            }

            if (IsKnockbackActive) return;

            if (ShouldFaceTarget)
            {
                Vector3 direction = _lockOn.Target.transform.position - _owner.transform.position;
                RotateTo(direction);
            }
            else if (ShouldFaceMouse
                && _player.PlayerInput.TryGetMousePositionOnPlane(_owner.transform.position, out Vector3 point))
                RotateTo(point - _owner.transform.position);
        }

        public bool UseRootMotion => _renderer != null && _renderer.isActiveAndEnabled
            && _renderer.UseRootMotion;

        public bool CanManualMove { get; set; } = true;
        public bool UseVerticalRootMotion { get; private set; }
        public VerticalMovementMode VerticalMode => UseVerticalRootMotion
            ? VerticalMovementMode.RootMotion
            : VerticalMovementMode.Normal;
        public Vector3 Velocity => _velocity;
        public bool IsGround => _characterController.isGrounded;
        public event System.Action OnTeleported;

        public void SetVerticalRootMotion(bool active)
        {
            UseVerticalRootMotion = active;

            _velocity = Vector3.zero;
            _verticalVelocity = 0f;

            if (active)
            {
                _knockbackVelocity = Vector3.zero;
                _knockbackRemaining = 0f;
            }
            
            if (!active)
                EndHitDistanceCorrection();
        }

        public void ApplyVerticalRootMotion(Vector3 deltaPosition)
        {
            if (_hitCorrectionRemaining > 0f)
            {
                float distance = Mathf.Min(
                    _hitCorrectionRemaining,
                    _hitCorrectionSpeed * Time.deltaTime
                );

                deltaPosition += _hitCorrectionDirection * distance;
                _hitCorrectionRemaining -= distance;
            }

            
            _characterController.Move(deltaPosition);
            
        }

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _player = owner as PlayerController;
            _movementCamera = _player.PlayerInput.MainCam.transform;
            _combat = owner.GetModule<PlayerCombatModule>();
            _lockOn = owner.GetModule<PlayerLockOnModule>();
            _renderer = owner.GetModule<PlayerRenderer>();
            _characterController = owner.GetComponent<CharacterController>();
            _originalColliderHeight = _characterController.height;
            _originalColliderCenter = _characterController.center;
            _vfxModule = owner.GetModule<VfxModule>();
            _limbTrails = owner.GetModule<AgentLimbTrailModule>();
            _statModule = owner.GetModule<IActorStatModule>();
            _climbModule = owner.GetModule<PlayerClimbModule>();
            Debug.Assert(_statModule != null, "플레이어 무버는 스탯모듈이 필요합니다");
        }

        public void SetColliderHeightRatio(float ratio)
        {
            float height = Mathf.Max(_characterController.radius * 2f,
                _originalColliderHeight * Mathf.Clamp01(ratio));
            Vector3 center = _originalColliderCenter;
            center.y -= (_originalColliderHeight - height) * 0.5f;
            _characterController.height = height;
            _characterController.center = center;
        }

        public void RestoreColliderSize()
        {
            _characterController.height = _originalColliderHeight;
            _characterController.center = _originalColliderCenter;
        }

        public void AfterInit()
        {
            _runtimeMoveSpeed = _statModule.GetSubStat(moveSpeedStat);

            _runtimeMoveSpeed.OnValueChanged += HandleMoveSpeedChange;

            // 구독만 해서는 현재 값이 자동으로 전달되지 않는다.
            _moveSpeed = _runtimeMoveSpeed.CurrentValue;
        }

        private void OnDestroy()
        {
            if (_runtimeMoveSpeed != null)
                _runtimeMoveSpeed.OnValueChanged -= HandleMoveSpeedChange;
        }

        private void HandleMoveSpeedChange(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            _moveSpeed = currentValue;
        }

        public void SetMovementVelocity(Vector3 velocity)
        {
            _autoVelocity = velocity;
        }

        public void MoveFastDownLadder(float deltaTime)
        {
            if (!_climbModule.IsFastDescending || !_characterController.enabled) return;

            Vector3 movement = -_climbModule.CurrentLadder.ClimbDirection
                * (_climbModule.FastDescendSpeed * deltaTime);
            Vector3 delta = _climbModule.CalculateRootMotionDelta(movement);
            Physics.SyncTransforms();
            _characterController.Move(delta);
        }

        public void ApplyRootMotion(Vector3 deltaPosition, Quaternion deltaRotation)
        {
            if (IsKnockbackActive || !isActiveAndEnabled || !UseRootMotion || _characterController == null
                || !_characterController.enabled) return;

            if (_player.IsClimbing)
            {
                if (_climbModule.IsFastDescending) return;
                Vector3 climbDelta = _climbModule.IsExitingAtTop
                    ? deltaPosition
                    : _climbModule.CalculateRootMotionDelta(deltaPosition);

                Physics.SyncTransforms();
                _characterController.Move(climbDelta);

                return;
            }
            
            if (UseVerticalRootMotion)
            {
                ApplyVerticalRootMotion(deltaPosition);
                return;
            }

            // 수직 이동은 기존 중력 계산을 사용한다.
            deltaPosition.y = 0f;
            if (InputDirForRootMotion)
                deltaPosition = WorldMovementDirection * deltaPosition.magnitude;
            _characterController.Move(deltaPosition);
            if (_renderer.UpdateRotationByAnimator && !InputDirForRootMotion)
                _owner.transform.rotation *= deltaRotation;
            
        }

        public void SetMovementDirection(Vector2 movementInput)
        {
            Vector3 newMovement = new Vector3(movementInput.x, 0, movementInput.y).normalized;
            /*if (_vfxModule != null && footStepEffect != null)
            {
                if(newMovement.magnitude > 0.01f && _movementDirection.magnitude <= 0.01f)
                    _vfxModule.PlayVfx(footStepEffect.AssetHash);
                else if(newMovement.magnitude <= 0.01f && _movementDirection.magnitude > 0.01f)
                    _vfxModule.StopVfx(footStepEffect.AssetHash);
            }*/
            _movementDirection = newMovement;
        }
        
        public void Teleport(Vector3 position)
        {
            Teleport(position, _owner.transform.rotation);
        }

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            bool wasEnabled = _characterController.enabled;
            
            _characterController.enabled = false;
            _owner.transform.SetPositionAndRotation(position, rotation);
            _characterController.enabled = wasEnabled;

            _velocity = Vector3.zero;
            _autoVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _limbTrails.ClearTrails();
            OnTeleported?.Invoke();
        }

        public void RotateTo(Vector3 direction)
        {
            direction.y = 0;
            if (direction.sqrMagnitude < Mathf.Epsilon) return;
            _owner.transform.forward = direction.normalized;
        }
        //과제요. 공격시 마우스 방향으로 회전하게 하세요. 선착순 3명. 아까 했던 3명은 제외.

        private void FixedUpdate()
        {
            if (_characterController == null || !_characterController.enabled) return;

            if (_player.IsClimbing || UseVerticalRootMotion)
            {
                _velocity = Vector3.zero;
                _verticalVelocity = 0;
                //루트모션으로 움직일 것 이기 대문에
            }
            else
            {
                CalculateMovement();
                ApplyGravity();
                Move();
            }
            _knockbackRemaining = Mathf.Max(0f, _knockbackRemaining - Time.fixedDeltaTime);
        }

        private void CalculateMovement()
        {
            // 사망 후에는 남아 있는 넉백이나 이동 입력도 적용하지 않는다.
            if (_player.IsDead)
            {
                _velocity = Vector3.zero;
                return;
            }
            if (IsKnockbackActive)
            {
                _velocity = _knockbackVelocity * Mathf.Min(Time.fixedDeltaTime, _knockbackRemaining);
                return;
            }
            if(CanManualMove)
                _velocity = WorldMovementDirection;
            else
                _velocity = _autoVelocity;

            _velocity *= _moveSpeed * Time.fixedDeltaTime;
//3명까지 - 회전에 러프를 적용시켜 보세요.
            if (_velocity.sqrMagnitude > 0
                && !ShouldFaceMouse
                && !ShouldFaceTarget
                && (IsInputDirectedRun || !UseRootMotion || !_renderer.UpdateRotationByAnimator))
            {
                float rotationSpeed = 8f;
                Quaternion targetRotation = Quaternion.LookRotation(_velocity);
                _owner.transform.rotation = Quaternion.Lerp(_owner.transform.rotation,
                                targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
                //transform.forward = _velocity;
            if (UseRootMotion)
                _velocity = Vector3.zero;
        }

        private void ApplyGravity()
        {
            if (IsGround && _verticalVelocity < 0)
                _verticalVelocity = -0.03f;
            else
                _verticalVelocity += gravity * Time.fixedDeltaTime;

            _velocity.y = _verticalVelocity * Time.fixedDeltaTime;
        }

        private void Move()
        {
            _characterController.Move(_velocity);
        }

        public void ApplyKnockback(Vector3 direction, float speed, float duration)
        {
            if (UseVerticalRootMotion) return;

            direction.y = 0f;
            if (!isActiveAndEnabled || _characterController == null || !_characterController.enabled
                || direction.sqrMagnitude < Mathf.Epsilon || speed <= 0f || duration <= 0f) return;
            _knockbackVelocity = direction.normalized * speed;
            _knockbackRemaining = duration;
        }
        
        
        #region 넉백 보정 section

        [Header("넉백 보정 관련")]
        [SerializeField, Min(0.01f)] private float hitCorrectionDuration = 0.25f;

        private Vector3 _hitCorrectionDirection;
        private float _hitCorrectionRemaining;
        private float _hitCorrectionSpeed;

        public void BeginHitDistanceCorrection(Vector3 direction, float distance)
        {
            direction.y = 0f;

            _hitCorrectionDirection = direction.normalized;
            _hitCorrectionRemaining = Mathf.Max(0f, distance); //- 방지
            _hitCorrectionSpeed = _hitCorrectionRemaining / hitCorrectionDuration; //필요 거리만큼 보정 시간을 나눠 속도 구하기.
        }
        
        
        public void EndHitDistanceCorrection()
        {
            _hitCorrectionRemaining = 0f;
        }

        #endregion

    }
}
