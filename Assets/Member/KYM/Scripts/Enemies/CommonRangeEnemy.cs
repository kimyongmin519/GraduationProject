using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Enemies.Navigation;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class CommonRangeEnemy : AbstractEnemy, IHasRangeData
    {
        [field: SerializeField] public RangeEnemyDataSO RangeData { get; private set; }
        [field: SerializeField] public AnimParamSO Idle { get; private set; }
        [field: SerializeField] public AnimParamSO Walk { get; private set; }
        [field: SerializeField] public AnimParamSO Run { get; private set; }
    }
}
