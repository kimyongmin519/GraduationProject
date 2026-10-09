using Member.KYM.Scripts.Enemies.Navigation;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Enemies
{
    public class CommonRangeEnemy : AbstractEnemy, IHasRangeData
    {
        [field:SerializeField] public RangeEnemyDataSO RangeData { get; private set; }
    }
}