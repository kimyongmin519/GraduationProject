using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using Member.PJM.Scripts.Effects;

namespace Member.PJM.Scripts.Combat
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WeaponSweepHitDetector))]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.Demo", null, null)]
    public sealed class WeaponSparkEmitter : MonoBehaviour
    {
        [SerializeField] private WeaponSweepHitDetector hitDetector;
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO sparkParticle;
        [SerializeField] private float surfaceOffset = 0.01f;

        private void Awake()
        {
            if (hitDetector == null)
                hitDetector = GetComponent<WeaponSweepHitDetector>();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        public void Configure(WeaponSweepHitDetector detector, PoolManagerSO manager,
            PoolItemSO particle, float offset)
        {
            Unsubscribe();
            hitDetector = detector;
            poolManager = manager;
            sparkParticle = particle;
            surfaceOffset = offset;
            if (isActiveAndEnabled)
                Subscribe();
        }

        private void HandleHit(Collider target, RaycastHit hit)
        {
            Vector3 up = Mathf.Abs(Vector3.Dot(hit.normal, Vector3.up)) > 0.99f
                ? Vector3.forward : Vector3.up;
            PooledParticleEffectPlayer.TryPlay(poolManager, sparkParticle,
                hit.point + hit.normal * surfaceOffset, Quaternion.LookRotation(hit.normal, up));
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
