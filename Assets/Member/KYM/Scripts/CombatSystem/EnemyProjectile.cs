using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class EnemyProjectile : MonoBehaviour
    {
        public event Action<RaycastHit, DamageDataContext> OnHit;

        [SerializeField, Min(0.1f)] private float speed = 15f;
        [SerializeField, Min(0.01f)] private float radius = 0.06f;
        [SerializeField] private LayerMask collisionMask;

        private DamageDataContext _damage;
        private float _remainingDistance;
        private PhysicsScene _physics;

        public void Launch(DamageDataContext damage)
        {
            _damage = damage;
            _remainingDistance = damage.AttackRange;
            _physics = gameObject.scene.GetPhysicsScene();
        }

        private void Update()
        {
            if (Advance(Time.deltaTime)) Destroy(gameObject);
        }

        private bool Advance(float deltaTime)
        {
            float step = Mathf.Min(speed * deltaTime, _remainingDistance);
            Vector3 direction = transform.forward;
            // 한 프레임 동안 화살촉이 지나가는 구간 전체를 검사한다.
            if (_physics.SphereCast(transform.position, radius, direction, out RaycastHit hit,
                    step, collisionMask, QueryTriggerInteraction.Ignore))
            {
                transform.position += direction * hit.distance;
                OnHit?.Invoke(hit, _damage);
                return true;
            }

            transform.position += direction * step;
            _remainingDistance -= step;
            return _remainingDistance <= 0f;
        }
    }
}
