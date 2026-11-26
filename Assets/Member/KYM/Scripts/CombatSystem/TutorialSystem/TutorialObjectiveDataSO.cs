using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public abstract class TutorialObjectiveDataSO : ScriptableObject
    {
        [field: SerializeField, TextArea] public string ContentStr { get; private set; }

        [field: SerializeField, Min(1)] public int TargetCount { get; private set; } = 1;

        public virtual bool ShowInUI => true;

        public abstract TutorialObjective CreateRuntime(TutorialContext context);
    }
}
