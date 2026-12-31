using GGMLib.ObjectPool.Runtime;
using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Effects
{
    public static class PooledParticleEffectPlayer
    {
        private static readonly Dictionary<EntityId, PooledParticleReturner> ReturnerCache = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            ReturnerCache.Clear();
        }

        public static bool TryPlay(PoolManagerSO poolManager, PoolItemSO poolItem,
            Vector3 position, Quaternion rotation)
        {
            if (poolManager == null || poolItem == null)
                return false;

            IPoolable poolable = poolManager.Pop<IPoolable>(poolItem);
            GameObject effectObject = poolable?.GameObject;
            if (effectObject == null)
                return false;

            PooledParticleReturner returner = GetReturner(effectObject);
            ParticleSystem[] particles = returner.Particles;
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

            returner.Schedule(poolManager, poolable, Mathf.Max(duration, 0.01f));
            return true;
        }

        private static PooledParticleReturner GetReturner(GameObject effectObject)
        {
            EntityId entityId = effectObject.GetEntityId();
            if (ReturnerCache.TryGetValue(entityId, out PooledParticleReturner returner) &&
                returner != null && returner.gameObject == effectObject)
                return returner;

            returner = effectObject.GetComponent<PooledParticleReturner>();
            if (returner == null)
                returner = effectObject.AddComponent<PooledParticleReturner>();
            ReturnerCache[entityId] = returner;
            return returner;
        }
    }
}
