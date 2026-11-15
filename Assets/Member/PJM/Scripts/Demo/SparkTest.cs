using GGMLib.ObjectPool.Runtime;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;
using UnityEngine.Rendering;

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
        [Header("기존 피격 설정")]
        [SerializeField] private ActorSubStatSO targetStatDefinition;
        [SerializeField] private Volume cameraEffectPp;
        [SerializeField] private bool useDefaultHitReaction = true;

        protected override void Awake()
        {
            base.Awake();

            WeaponSparkEmitter sparkEmitter = GetComponent<WeaponSparkEmitter>();
            if (sparkEmitter == null)
                sparkEmitter = gameObject.AddComponent<WeaponSparkEmitter>();
            sparkEmitter.Configure(this, poolManager, sparkParticle, surfaceOffset);

            if (!useDefaultHitReaction)
                return;

            PlayerAttackHandler attackHandler = GetComponent<PlayerAttackHandler>();
            if (attackHandler == null)
                attackHandler = gameObject.AddComponent<PlayerAttackHandler>();
            attackHandler.Configure(this, targetStatDefinition, cameraEffectPp);
        }
    }
}
