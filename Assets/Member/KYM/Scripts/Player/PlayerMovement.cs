using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents.StatSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    

    public class PlayerMovement : MonoBehaviour, IModule, IControlMovement, IAfterInitModule
    {
        [SerializeField] private StatSO moveSpeedStat;
        [SerializeField] private float gravity = -9.8f;
        //[SerializeField] private AssetNameSO footStepEffect;
        
        private Vector3 _velocity;
        private float _verticalVelocity;
        private Vector3 _movementDirection;
        private CharacterController _characterController;
        private ModuleOwner _owner;
        private VfxModule _vfxModule;
        private IStatModule _statModule; //스탯 모듈
        private Vector3 _autoVelocity;
        private float _moveSpeed; //변수 이름

        public bool CanManualMove { get; set; } = true;
        public Vector3 Velocity => _velocity;
        public bool IsGround => _characterController.isGrounded;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _characterController = owner.GetComponent<CharacterController>();
            _vfxModule = owner.GetModule<VfxModule>();
            _statModule = owner.GetModule<IStatModule>();
            Debug.Assert(_statModule != null, "플레이어 무버는 스탯모듈이 필요합니다");
        }
        
        public void AfterInit()
        {
            //if (footStepEffect != null) _vfxModule?.StopVfx(footStepEffect.AssetHash);
            _moveSpeed 
                = _statModule.SubscribeStat(moveSpeedStat.AssetIndex, HandleMoveSpeedChange, moveSpeedStat.BaseValue);
        }

        private void OnDestroy()
        {
            _statModule?.UnSubscribeStat(moveSpeedStat.AssetIndex, HandleMoveSpeedChange);
        }

        private void HandleMoveSpeedChange(StatSO stat, float currentValue, float prevValue)
        {
            _moveSpeed = currentValue;
        }

        public void SetMovementVelocity(Vector3 velocity)
        {
            _autoVelocity = velocity;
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

        public void RotateTo(Vector3 direction)
        {
            direction.y = 0;
            if (direction.sqrMagnitude < Mathf.Epsilon) return;
            _owner.transform.forward = direction.normalized;
        }
        //과제요. 공격시 마우스 방향으로 회전하게 하세요. 선착순 3명. 아까 했던 3명은 제외.

        private void FixedUpdate()
        {
            CalculateMovement();
            ApplyGravity();
            Move();
        }

        private void CalculateMovement()
        {
            if(CanManualMove)
                _velocity = Quaternion.Euler(0, -45f, 0) * _movementDirection;
            else 
                _velocity = _autoVelocity;
            
            _velocity *= _moveSpeed * Time.fixedDeltaTime;
//3명까지 - 회전에 러프를 적용시켜 보세요. 
            if (_velocity.sqrMagnitude > 0)
            {
                float rotationSpeed = 8f;
                Quaternion targetRotation = Quaternion.LookRotation(_velocity);
                _owner.transform.rotation = Quaternion.Lerp(_owner.transform.rotation,
                                targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
                //transform.forward = _velocity;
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


        
    }
}
