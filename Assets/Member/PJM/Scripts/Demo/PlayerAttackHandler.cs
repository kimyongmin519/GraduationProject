using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    [DisallowMultipleComponent]
    public sealed class PlayerAttackHandler : MonoBehaviour, IModule
    {
        [SerializeField, Min(0f)] private float damageAmount = 10f;
        [SerializeField] private bool isCritical;
        [SerializeField] private Vector2 knockbackForce;
        [SerializeField, Min(0f)] private float knockbackDuration;

        private readonly Dictionary<Collider, DamageTargetCache> _targetCache = new();
        private ModuleOwner _owner;
        private WeaponSweepHitDetector _hitDetector;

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

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _hitDetector = owner.GetModule<WeaponSweepHitDetector>();
            Debug.Assert(_hitDetector != null, "PlayerAttackHandler에는 WeaponSweepHitDetector 모듈이 필요합니다.", this);

            Subscribe();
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

            Vector3 origin = _owner.transform.position;
            Vector3 knockbackDirection = target.bounds.center - origin;
            knockbackDirection.y = 0f;

            var damageData = new DamageData(damageAmount, hit.point, hit.normal, _owner, isCritical)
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
            if (_hitDetector == null)
                return;
            _hitDetector.HitDetected -= HandleHit;
            _hitDetector.HitDetected += HandleHit;
        }

        private void Unsubscribe()
        {
            if (_hitDetector != null)
                _hitDetector.HitDetected -= HandleHit;
        }
    }
}
