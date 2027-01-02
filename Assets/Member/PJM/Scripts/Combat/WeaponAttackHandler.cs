using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Combat
{
    [DisallowMultipleComponent]
    public abstract class WeaponAttackHandler : MonoBehaviour, IModule
    {
        private DamageDataContext? _currentDamage;
        private readonly HashSet<IDamageable> _hitTargets = new();
        private readonly Dictionary<Collider, DamageTargetCache> _targetCache = new();
        protected WeaponSweepHitDetector HitDetector { get; private set; }
        protected bool HasDamageData => _currentDamage.HasValue;

        public event System.Action<DamageDataContext> OnHit;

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
            HitDetector = owner.GetModule<WeaponSweepHitDetector>();
            Debug.Assert(HitDetector != null, "무기 공격 처리에는 WeaponSweepHitDetector 모듈이 필요합니다.", this);

            if (isActiveAndEnabled) Subscribe();
        }

        protected void OnEnable()
        {
            Subscribe();
        }

        protected void OnDisable()
        {
            Unsubscribe();
            ClearAttack();
            _targetCache.Clear();
        }

        public void SetDamageData(DamageDataContext damage) => _currentDamage = damage;

        public abstract void ClearAttack();

        protected void ResetDamage()
        {
            _currentDamage = null;
            _hitTargets.Clear();
        }

        private void HandleHit(Collider target, RaycastHit hit)
        {
            if (_currentDamage is not DamageDataContext damage)
                return;

            IDamageable damageable = GetDamageable(target);
            if (damageable == null || !_hitTargets.Add(damageable))
                return;

            damage.HitPoint = hit.point;
            damage.HitNormal = hit.normal;
            if (ApplyHit(damageable, ref damage))
                OnHit?.Invoke(damage);
        }

        protected abstract bool ApplyHit(IDamageable target, ref DamageDataContext damage);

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
            if (HitDetector == null)
                return;
            HitDetector.OnHitDetected -= HandleHit;
            HitDetector.OnHitDetected += HandleHit;
        }

        private void Unsubscribe()
        {
            if (HitDetector != null)
                HitDetector.OnHitDetected -= HandleHit;
        }
    }
}
