using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.StatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    public class NavAgentRenderer : AgentRenderer, IAfterInitModule
    {
        [SerializeField] private AnimParamSO speedParam;
        [SerializeField] private AnimParamSO moveSpeedMultiplierParam;
        [SerializeField] private StatSO moveSpeedStat;
        
        [Header("NavAgent의 position및 rotation 제어여부")]
        [SerializeField] private bool updateRotation;
        [SerializeField] private bool updatePosition;

        [Header("NavAgent의 회전을 무시하고 강제로 회전시키기")]
        [SerializeField] private bool forceRotation;
        [SerializeField] private float forceRotationSpeed;
        
        private INavMovement _navMovement;
        private IKnockbackable _knockback;
        private NavMeshAgent _navAgent;
        private IStatModule _statModule;
        
        private Vector2 _velocity;
        private Vector2 _smoothDeltaPosition;
        private float _moveSpeedMultiplier;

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
            Debug.Assert(_navMovement != null, "NavAgentRenderer는 INavMovement가 필요합니다.");
            _statModule = owner.GetModule<IStatModule>();
            Debug.Assert(_statModule != null, "NavAgentRenderer는 IStatModule 필요합니다.");
        }

        public void AfterInit()
        {
            _navAgent = _navMovement.NavAgent;
            _navAgent.updatePosition = updatePosition;
            _navAgent.updateRotation = updateRotation;

            _moveSpeedMultiplier = _statModule.SubscribeStat(
                moveSpeedStat.AssetIndex, HandleSpeedMultiplierChange, moveSpeedStat.BaseValue) * 0.1f;
            Animator.SetFloat(moveSpeedMultiplierParam.ParamHash, _moveSpeedMultiplier);
        }

        private void OnDestroy()
        {
            _statModule?.UnSubscribeStat(moveSpeedStat.AssetIndex, HandleSpeedMultiplierChange);
        }

        private void HandleSpeedMultiplierChange(StatSO stat, float currentValue, float prevValue)
        {
            _moveSpeedMultiplier = currentValue * 0.1f;
            Animator.SetFloat(moveSpeedMultiplierParam.ParamHash, _moveSpeedMultiplier);
        }

        protected override void ApplyRootMotion()
        {
            if(_navAgent == null || _knockback is { IsKnockbackActive: true }) return;

            Vector3 rootPosition = Animator.rootPosition;
            rootPosition.y = _navAgent.nextPosition.y; //다음 좌표의 y값을 가져온다.

            if (NavMesh.SamplePosition(rootPosition, out NavMeshHit hit, 0.5f, NavMesh.AllAreas))
            {
                _navAgent.nextPosition = rootPosition;
                _owner.transform.position = rootPosition;
            }

            if (UpdateRotationByAnimator)
            {
                _owner.transform.rotation = Animator.rootRotation;
            }
        }

        private void Update()
        {
            if (_knockback is { IsKnockbackActive: true })
            {
                _smoothDeltaPosition = Vector2.zero;
                _velocity = Vector2.zero;
                Animator.SetFloat(speedParam.ParamHash, 0f);
                return;
            }
            SynchronizeAnimatorAndNavAgent();
            ForceRotationControl();
        }

        private void SynchronizeAnimatorAndNavAgent()
        {
            if(_navAgent == null || !_navAgent.isOnNavMesh) return;

            Vector3 worldDeltaPosition = _navAgent.nextPosition - _owner.transform.position;
            worldDeltaPosition.y = 0; //y축은 자동 보정을 따라갈거라 냅두고
            
            float dx = Vector3.Dot(_owner.transform.right, worldDeltaPosition);
            float dy = Vector3.Dot(_owner.transform.forward, worldDeltaPosition);
            
            Vector2 deltaPosition = new Vector2(dx, dy);
            float smooth = Mathf.Min(1, Time.deltaTime / 0.1f);
            
            _smoothDeltaPosition = Vector2.Lerp(_smoothDeltaPosition, deltaPosition, smooth);
            
            _velocity = _smoothDeltaPosition / Time.deltaTime;

            //천천히 감속시작.
            if (_navAgent.remainingDistance <= _navAgent.stoppingDistance)
            {
                _velocity = Vector2.Lerp(Vector2.zero, _velocity, 
                    _navAgent.remainingDistance / _navAgent.stoppingDistance);
            }
            
            Animator.SetFloat(speedParam.ParamHash, _velocity.magnitude);
            
            float deltaMagnitude = worldDeltaPosition.magnitude;
            if(deltaMagnitude > _navAgent.radius * 0.5f)
            {
                _owner.transform.position = Vector3.Lerp(Animator.rootPosition, _navAgent.nextPosition, smooth);
            }
        }
        
        private void ForceRotationControl()
        {
            if(!forceRotation || _navAgent == null || !_navAgent.isOnNavMesh || _navMovement.IsArrived) 
                return;

            Vector3 desiredDirection = _navAgent.steeringTarget - _owner.transform.position; //다음 바라보는 지점
            if (desiredDirection.sqrMagnitude < 0.01f) return; //완전 정지상태에 가깝다면 회전안함.
            
            desiredDirection.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(desiredDirection.normalized);
            _owner.transform.rotation = Quaternion.RotateTowards(
                _owner.transform.rotation, targetRotation, forceRotationSpeed * Time.deltaTime);
        }
    }
}
