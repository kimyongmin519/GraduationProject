using UnityEngine;

using System;
using System.Collections.Generic;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(1000)]
    public class CameraOcclusionFader : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private LayerMask obstacleLayer;
        [SerializeField, Min(0.01f)] private float castRadius = 0.2f;
        [SerializeField] private float targetHeight = 1f;

        private RaycastHit[] _hitResults = new RaycastHit[32];
        private Collider[] _overlapResults = new Collider[32];
        private readonly Dictionary<Collider, OcclusionFadeTarget> _targetCache = new();
        private readonly HashSet<OcclusionFadeTarget> _currentTargets = new();
        private readonly HashSet<OcclusionFadeTarget> _previousTargets = new();

        private void LateUpdate()
        {
            if (target == null)
            {
                RestoreTargets();
                return;
            }

            Vector3 targetPosition = target.position + Vector3.up * targetHeight;
            Vector3 origin = transform.position;
            Vector3 offset = targetPosition - origin;

            _currentTargets.Clear();
            int hitCount;
            while (true)
            {
                hitCount = Physics.SphereCastNonAlloc(
                    origin, castRadius, offset.normalized,
                    _hitResults, offset.magnitude,
                    obstacleLayer, QueryTriggerInteraction.Ignore);
                if (hitCount < _hitResults.Length) break;
                Array.Resize(ref _hitResults, _hitResults.Length * 2);
            }

            for (int i = 0; i < hitCount; i++)
                CollectTarget(_hitResults[i].collider);

            int overlapCount;
            while (true)
            {
                overlapCount = Physics.OverlapSphereNonAlloc(
                    origin, castRadius, _overlapResults,
                    obstacleLayer, QueryTriggerInteraction.Ignore);
                if (overlapCount < _overlapResults.Length) break;
                Array.Resize(ref _overlapResults, _overlapResults.Length * 2);
            }

            for (int i = 0; i < overlapCount; i++)
                CollectTarget(_overlapResults[i]);

            foreach (OcclusionFadeTarget fadeTarget in _currentTargets)
                fadeTarget.SetOccluded(true);

            foreach (OcclusionFadeTarget fadeTarget in _previousTargets)
            {
                if (fadeTarget != null && !_currentTargets.Contains(fadeTarget))
                    fadeTarget.SetOccluded(false);
            }

            _previousTargets.Clear();
            _previousTargets.UnionWith(_currentTargets);
        }

        private void CollectTarget(Collider hitCollider)
        {
            if (!_targetCache.TryGetValue(hitCollider, out OcclusionFadeTarget fadeTarget))
            {
                fadeTarget = hitCollider.GetComponentInParent<OcclusionFadeTarget>();
                _targetCache.Add(hitCollider, fadeTarget);
            }
            if (fadeTarget != null && fadeTarget.enabled)
                _currentTargets.Add(fadeTarget);
        }

        private void RestoreTargets()
        {
            foreach (OcclusionFadeTarget fadeTarget in _previousTargets)
            {
                if (fadeTarget != null)
                    fadeTarget.SetOccluded(false);
            }
            _previousTargets.Clear();
            _currentTargets.Clear();
        }

        private void OnDisable()
        {
            RestoreTargets();
            _targetCache.Clear();
        }
    }
}
