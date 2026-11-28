using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Attack Hit Objective", menuName = "KymSO/Tutorial/Attack Hit Objective")]
    public class AttackHitObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField] public WeaponAttackType AttackType { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new AttackHitObjective(this, context);
        }
    }
}
