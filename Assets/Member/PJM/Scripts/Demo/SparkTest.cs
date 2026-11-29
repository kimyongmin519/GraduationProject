using GGMLib.ModuleSystems;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using Member.PJM.Scripts.Combat;

namespace Member.PJM.Scripts.Demo
{
    // 기존 프리팹과 PlayerWeaponHolder를 위한 호환 컴포넌트입니다.
    // 새 오브젝트에는 WeaponSweepHitDetector와 필요한 처리 컴포넌트를 직접 사용합니다.
    [DisallowMultipleComponent]
    public sealed class SparkTest : WeaponSweepHitDetector
    {
        [Header("기존 스파크 설정")]
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO sparkParticle;
        [SerializeField] private float surfaceOffset = 0.01f;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);

            WeaponSparkEmitter sparkEmitter = GetComponent<WeaponSparkEmitter>();
            if (sparkEmitter == null)
                sparkEmitter = gameObject.AddComponent<WeaponSparkEmitter>();
            sparkEmitter.Configure(this, poolManager, sparkParticle, surfaceOffset);
        }
    }
}
