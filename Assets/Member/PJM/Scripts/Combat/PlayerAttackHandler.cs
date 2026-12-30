using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.PJM.Scripts.Combat
{
    [DisallowMultipleComponent]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.Demo", null, null)]
    public sealed class PlayerAttackHandler : MonoBehaviour, IModule
    {
        private DamageDataContext? _currentDamage;
        private readonly HashSet<IDamageable> _hitTargets = new();
        private readonly Dictionary<Collider, DamageTargetCache> _targetCache = new();
        private WeaponSweepHitDetector _hitDetector;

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
            ClearAttack();
            _targetCache.Clear();
        }

        public void SetDamageData(DamageDataContext damage) => _currentDamage = damage;

        public void ClearAttack()
        {
            _currentDamage = null;
            _hitTargets.Clear();
            if (_hitDetector != null)
                _hitDetector.EndAttack();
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
            damageable.ApplyDamage(damage);
            
            OnHit?.Invoke(damage);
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
            _hitDetector.OnHitDetected -= HandleHit;
            _hitDetector.OnHitDetected += HandleHit;
        }

        private void Unsubscribe()
        {
            if (_hitDetector != null)
                _hitDetector.OnHitDetected -= HandleHit;
        }
    }
}
