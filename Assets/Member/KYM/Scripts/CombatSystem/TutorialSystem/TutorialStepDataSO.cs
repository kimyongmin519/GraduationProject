using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public enum TutorialStepType
    {
        Parallel,
        Sequential
    }
    
    [CreateAssetMenu(fileName = "Tutorial step", menuName = "KymSO/Tutorial/StepData", order = 0)]
    public class TutorialStepDataSO : ScriptableObject
    {
        [field: SerializeField]
        public string Title { get; private set; }

        [field: SerializeField, TextArea]
        public string Description { get; private set; }

        [field: SerializeField]
        public TutorialStepType StepType { get; private set; }

        [field: SerializeField]
        public TutorialObjectiveDataSO[] Objectives { get; private set; }
    }
}
