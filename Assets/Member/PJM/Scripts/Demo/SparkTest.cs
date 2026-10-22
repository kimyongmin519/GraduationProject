using System.Collections;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    public class SparkTest : MonoBehaviour
    {
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO sparkParticle;
        [SerializeField] private float detectDelay = 0.2f;
        [SerializeField] private Collider sourceCollider;
        [SerializeField] private float surfaceOffset = 0.01f;
        
        private float _curTime;

        private void Awake()
        {
            if (sourceCollider == null)
                sourceCollider = GetComponentInChildren<Collider>();
        }

        private void Update()
        {
            if(_curTime <= detectDelay)
                _curTime += Time.deltaTime;
        }
        
        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Collideable") && _curTime >= detectDelay)
            {
                if (!TryGetSurface(other, out RaycastHit hit))
                    return;

                Vector3 hitPoint = hit.point;
                Vector3 surfaceNormal = hit.normal;
                Vector3 up = Mathf.Abs(Vector3.Dot(surfaceNormal, Vector3.up)) > 0.99f
                    ? Vector3.forward : Vector3.up;
                Quaternion rotation = Quaternion.LookRotation(surfaceNormal, up);

                PoolableVfx spark = poolManager.Pop<PoolableVfx>(sparkParticle);
                // 풀에서 재활성화되며 재생된 입자가 이전 방향으로 남지 않도록 비웁니다.
                foreach (ParticleSystem particle in spark.GetComponentsInChildren<ParticleSystem>(true))
                    particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        
                spark.PlayVfx(hitPoint + surfaceNormal * surfaceOffset, rotation);
                _curTime = 0;
                StartCoroutine(Push(spark));
            }
        }

        private bool TryGetSurface(Collider other, out RaycastHit hit)
        {
            Vector3 origin = sourceCollider != null ? sourceCollider.bounds.center : transform.position;
            Vector3 point = other.ClosestPointOnBounds(origin);
            Vector3 normal = origin - point;

            if (sourceCollider != null && Physics.ComputePenetration(
                    sourceCollider, sourceCollider.transform.position, sourceCollider.transform.rotation,
                    other, other.transform.position, other.transform.rotation,
                    out Vector3 separationDirection, out _))
                normal = separationDirection;

            if (normal.sqrMagnitude < 0.000001f)
                normal = origin - other.bounds.center;
            if (normal.sqrMagnitude < 0.000001f)
                normal = transform.forward;
            normal.Normalize();

            // 대상 바깥에서 역방향으로 쏴 실제 표면 위치와 법선을 얻습니다.
            float reach = Vector3.Distance(origin, other.bounds.center) + other.bounds.extents.magnitude + 1f;
            var ray = new Ray(origin + normal * reach, -normal);
            // 방출 방향에는 실제로 맞은 표면의 법선만 사용합니다.
            return other.Raycast(ray, out hit, reach * 2f);
        }


        private IEnumerator Push(PoolableVfx poolable)
        {
            yield return new WaitForSeconds(poolable.PlayableVfx.VfxDuration);
            poolManager.Push(poolable);
        }
    }
}
