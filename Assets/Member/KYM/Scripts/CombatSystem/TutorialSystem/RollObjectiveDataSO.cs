using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Roll Objective", menuName = "KymSO/Tutorial/Roll Objective")]
    public class RollObjectiveDataSO : TutorialObjectiveDataSO
    {
        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new RollObjective(this, context);
        }
    }
}
