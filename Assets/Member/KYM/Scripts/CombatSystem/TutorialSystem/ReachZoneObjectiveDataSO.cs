using Member.KYM.Scripts.CoreSystem.DataSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Reach Zone Objective", menuName = "KymSO/Tutorial/Reach Zone Objective")]
    public class ReachZoneObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField] public AssetNameSO TargetLocation { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new ReachZoneObjective(this, context);
        }
    }
}
