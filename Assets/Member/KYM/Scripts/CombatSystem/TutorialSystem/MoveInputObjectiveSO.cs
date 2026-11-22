using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Move Input Objective", menuName = "KymSO/Tutorial/Move Input Objective")]
    public class MoveInputObjectiveDataSO : TutorialObjectiveDataSO
    {
        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new MoveInputObjective(this, context);
        }
    }
}