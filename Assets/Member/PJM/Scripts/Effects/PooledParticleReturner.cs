using System.Collections;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;

namespace Member.PJM.Scripts.Effects
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.Demo", null, null)]
    public sealed class PooledParticleReturner : MonoBehaviour
    {
        private Coroutine _returnRoutine;
        private ParticleSystem[] _particles;

        public ParticleSystem[] Particles =>
            _particles ??= GetComponentsInChildren<ParticleSystem>(true);

        public void Schedule(PoolManagerSO poolManager, IPoolable poolable, float delay)
        {
            if (_returnRoutine != null)
                StopCoroutine(_returnRoutine);
            _returnRoutine = StartCoroutine(ReturnAfterDelay(poolManager, poolable, delay));
        }

        private IEnumerator ReturnAfterDelay(PoolManagerSO poolManager, IPoolable poolable, float delay)
        {
            yield return new WaitForSeconds(delay);
            _returnRoutine = null;
            poolManager.Push(poolable);
        }

        private void OnDisable()
        {
            _returnRoutine = null;
        }
    }
}
