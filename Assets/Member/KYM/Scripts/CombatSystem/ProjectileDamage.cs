using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    [RequireComponent(typeof(EnemyProjectile))]
    public class ProjectileDamage : MonoBehaviour
    {
        private EnemyProjectile _projectile;

        private void Awake() => _projectile = GetComponent<EnemyProjectile>();
        private void OnEnable() => _projectile.OnHit += ApplyHit;
        private void OnDisable() => _projectile.OnHit -= ApplyHit;

        private static void ApplyHit(RaycastHit hit, DamageDataContext damage)
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target == null) return;

            damage.HitPoint = hit.point;
            damage.HitNormal = -damage.KnockbackDirection;
            target.ApplyDamage(damage);
        }
    }
}
