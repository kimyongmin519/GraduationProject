using GGMLib.ModuleSystems;
using UnityEngine;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    public class NavMovement : MonoBehaviour, IModule, INavMovement, IKnockbackable
    {
        public NavMeshAgent NavAgent { get; private set; }

        private Vector3 _knockbackVelocity;
        private float _knockbackRemaining;
        private bool _resumeStopped;
        public bool IsKnockbackActive => _knockbackRemaining > 0f;
        private bool CanUseAgent => NavAgent != null && NavAgent.isActiveAndEnabled && NavAgent.isOnNavMesh;

        public void ApplyKnockback(Vector3 direction, float speed, float duration)
        {
            direction.y = 0f;
            if (!isActiveAndEnabled || !CanUseAgent || direction.sqrMagnitude < Mathf.Epsilon
                || speed <= 0f || duration <= 0f) return;
            if (!IsKnockbackActive) _resumeStopped = NavAgent.isStopped;
            _knockbackVelocity = direction.normalized * speed;
            _knockbackRemaining = duration;
            NavAgent.isStopped = true;
            NavAgent.velocity = Vector3.zero;
        }

        private void LateUpdate()
        {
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
            if (IsKnockbackActive) EndKnockback();
        }

        private void EndKnockback()
        {
            if (CanUseAgent) NavAgent.isStopped = _resumeStopped;
            _knockbackRemaining = 0f;
            _knockbackVelocity = Vector3.zero;
        }
        public Vector3 Velocity
        {
            get => NavAgent != null ? NavAgent.velocity : Vector3.zero;
            set
            {
                if(NavAgent != null && !IsKnockbackActive)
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
                    if (IsKnockbackActive) _resumeStopped = value;
                    else NavAgent.isStopped = value;
                }
            }
        }
        public bool IsArrived
            => NavAgent != null
                && (!NavAgent.pathPending && NavAgent.remainingDistance <= NavAgent.stoppingDistance * 0.5f);

        public void Initialize(ModuleOwner owner)
        {
            NavAgent = owner.GetComponent<NavMeshAgent>();
            Debug.Assert(NavAgent != null, $"NavMovement는 반드시 owner NavMeshAgent가 있어야 합니다. {gameObject.name}");
        }

        public void SetDestination(Vector3 destination)
        {
            NavAgent.SetDestination(destination);
        }
    }
}