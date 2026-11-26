using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Delay Objective", menuName = "KymSO/Tutorial/Delay Objective")]
    public class DelayObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField, Min(0.01f)] public float Duration { get; private set; } = 3f;
        public override bool ShowInUI => false;

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new DelayObjective(this);
        }
    }
}
