using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "Tutorial Objective", menuName = "KymSO/Tutorial/Objective data", order = 0)]
    public class TutorialObjectiveDataSO : ScriptableObject
    {
        [field: SerializeField, TextArea]
        public string ContentStr { get; private set; }

        [field: SerializeField, Min(1)]
        public int TargetCount { get; private set; } = 1;
    }
}
