using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Tutorial Objective", menuName = "KymSO/Tutorial/Objective data", order = 0)]
    public class TutorialObjectiveDataSO : ScriptableObject
    {
        [field:SerializeField] public string ContentStr { get; set; }
        [field:SerializeField] public int TargetCount { get; set; }
    }
}