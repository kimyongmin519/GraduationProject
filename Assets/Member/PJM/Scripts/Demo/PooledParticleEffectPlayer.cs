using GGMLib.ObjectPool.Runtime;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    public static class PooledParticleEffectPlayer
    {
        public static bool TryPlay(PoolManagerSO poolManager, PoolItemSO poolItem,
            Vector3 position, Quaternion rotation)
        {
            if (poolManager == null || poolItem == null)
                return false;

            IPoolable poolable = poolManager.Pop<IPoolable>(poolItem);
            GameObject effectObject = poolable?.GameObject;
            if (effectObject == null)
                return false;

            ParticleSystem[] particles = effectObject.GetComponentsInChildren<ParticleSystem>(true);
            if (particles.Length == 0)
            {
                poolManager.Push(poolable);
                return false;
            }

            effectObject.transform.SetPositionAndRotation(position, rotation);
            float duration = 0f;
            foreach (ParticleSystem particle in particles)
            {
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ParticleSystem.MainModule main = particle.main;
                duration = Mathf.Max(duration,
                    main.startDelay.constantMax + main.duration + main.startLifetime.constantMax);
                particle.Play(false);
            }

            PooledParticleReturner returner = effectObject.GetComponent<PooledParticleReturner>();
            if (returner == null)
                returner = effectObject.AddComponent<PooledParticleReturner>();
            returner.Schedule(poolManager, poolable, Mathf.Max(duration, 0.01f));
            return true;
        }
    }
}
