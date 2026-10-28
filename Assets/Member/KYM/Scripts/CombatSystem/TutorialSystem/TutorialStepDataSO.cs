using UnityEngine;
using UnityEngine.Serialization;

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
        [field:SerializeField] public string Title { get; set; }
        [field:SerializeField] public string Description { get; set; }
        [field:SerializeField] public TutorialObjectiveDataSO[] Objectives { get; set; }
    }
}