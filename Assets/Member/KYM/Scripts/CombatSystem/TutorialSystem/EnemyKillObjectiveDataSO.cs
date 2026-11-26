using Member.KYM.Scripts.Enemies;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Enemy Kill Objective", menuName = "KymSO/Tutorial/Enemy Kill Objective")]
    public class EnemyKillObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField, Tooltip("비우면 적 종류와 관계없이 플레이어가 처치한 적을 계산합니다.")]
        public EnemyDataSO TargetEnemy { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new EnemyKillObjective(this, context);
        }
    }
}
