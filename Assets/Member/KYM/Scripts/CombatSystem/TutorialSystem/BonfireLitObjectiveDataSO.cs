using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "BonfireLitObjective", menuName = "KymSO/Tutorial/Bonfire Lit Objective")]
    public class BonfireLitObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField] public int CheckpointId { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new BonfireLitObjective(this, context);
        }
    }
}
