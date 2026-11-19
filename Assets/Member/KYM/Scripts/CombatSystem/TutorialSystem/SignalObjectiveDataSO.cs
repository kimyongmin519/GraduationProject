using Member.KYM.Scripts.CoreSystem.DataSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Signal Objective", menuName = "KymSO/Tutorial/Signal Objective")]
    public class SignalObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField] public AssetNameSO TargetSignal { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new SignalObjective(this, context);
        }
    }
}