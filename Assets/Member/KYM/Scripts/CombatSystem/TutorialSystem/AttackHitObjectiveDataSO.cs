using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Enemies;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Attack Hit Objective", menuName = "KymSO/Tutorial/Attack Hit Objective")]
    public class AttackHitObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField] public WeaponAttackType AttackType { get; private set; }
        [field: SerializeField, Tooltip("비우면 Dummy를 포함한 전체 대상의 명중을 계산합니다.")]
        public EnemyDataSO TargetEnemy { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new AttackHitObjective(this, context);
        }
    }
}
