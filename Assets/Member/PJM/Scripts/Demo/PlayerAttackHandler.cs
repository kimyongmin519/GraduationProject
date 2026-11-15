using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WeaponSweepHitDetector))]
    public sealed class PlayerAttackHandler : MonoBehaviour
    {
        [SerializeField] private WeaponSweepHitDetector hitDetector;
        [SerializeField] private ModuleOwner attacker;
        [SerializeField, Min(0f)] private float damageAmount = 10f;
        [SerializeField] private bool isCritical;
        [SerializeField] private Vector2 knockbackForce;
        [SerializeField, Min(0f)] private float knockbackDuration;

        private readonly Dictionary<Collider, DamageTargetCache> _targetCache = new();

        private sealed class DamageTargetCache
        {
            public readonly IDamageable Damageable;
            public readonly Component Component;

            public DamageTargetCache(IDamageable damageable)
            {
                Damageable = damageable;
                Component = damageable as Component;
            }

            public bool IsDestroyed => Damageable != null && Component == null;
        }

        private void Awake()
        {
            if (hitDetector == null)
                hitDetector = GetComponent<WeaponSweepHitDetector>();
            if (attacker == null)
                attacker = GetComponentInParent<ModuleOwner>();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            _targetCache.Clear();
        }

        public void Configure(WeaponSweepHitDetector detector, ModuleOwner attackerOwner)
        {
            Unsubscribe();
            hitDetector = detector;
            attacker = attackerOwner;
            _targetCache.Clear();
            if (isActiveAndEnabled)
                Subscribe();
        }

        public void SetDamage(float amount, bool critical = false)
        {
            damageAmount = Mathf.Max(0f, amount);
            isCritical = critical;
        }

        private void HandleHit(Collider target, RaycastHit hit)
        {
            IDamageable damageable = GetDamageable(target);
            if (damageable == null)
                return;

            Vector3 origin = attacker != null ? attacker.transform.position : transform.position;
            Vector3 knockbackDirection = target.bounds.center - origin;
            knockbackDirection.y = 0f;

            var damageData = new DamageData(damageAmount, hit.point, hit.normal, attacker, isCritical)
            {
                KnockbackForce = knockbackForce,
                KnockbackDuration = knockbackDuration,
                KnockbackDirection = knockbackDirection.normalized
            };
            damageable.ApplyDamage(damageData);
        }

        private IDamageable GetDamageable(Collider target)
        {
            if (_targetCache.TryGetValue(target, out DamageTargetCache cached))
            {
                if (!cached.IsDestroyed)
                    return cached.Damageable;
                _targetCache.Remove(target);
            }

            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            _targetCache[target] = new DamageTargetCache(damageable);
            return damageable;
        }

        private void Subscribe()
        {
            if (hitDetector == null)
                return;
            hitDetector.HitDetected -= HandleHit;
            hitDetector.HitDetected += HandleHit;
        }

        private void Unsubscribe()
        {
            if (hitDetector != null)
                hitDetector.HitDetected -= HandleHit;
        }
    }
}
