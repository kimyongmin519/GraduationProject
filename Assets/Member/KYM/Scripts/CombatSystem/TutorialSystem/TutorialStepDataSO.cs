using UnityEngine;

using Member.KYM.Scripts.Player;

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
        [field: SerializeField] public string Title { get; private set; }

        [field: SerializeField] public TutorialStepType StepType { get; private set; }

        [field: SerializeField, HideInInspector] public TutorialObjectiveDataSO[] Objectives { get; private set; }
        [field: Header("스텝 진행 중 허용할 입력")]
        [field: SerializeField] public PlayerInputMask AllowedInputs { get; private set; } = PlayerInputMask.All;

        #region 저장 관련

        [field: Tooltip("끄면 스텝 완료 여부만 저장하고, 진행 중인 목표 카운트는 다시 시작할 때 초기화합니다.")]
        [field: SerializeField] public bool SaveObjectiveProgress { get; private set; } = true;
        [field:SerializeField] public string ProgressKey { get; private set; }
        [field:SerializeField] public TutorialObjectiveEntry[] ObjectiveEntries { get; private set; }

        #endregion
        
        [ContextMenu("기존 목표 목록 변환")]
        private void MigrateObjectives()
        {
            if (string.IsNullOrEmpty(ProgressKey))
                ProgressKey = System.Guid.NewGuid().ToString("N");

            if ((ObjectiveEntries == null || ObjectiveEntries.Length == 0) && Objectives != null)
            {
                ObjectiveEntries = new TutorialObjectiveEntry[Objectives.Length];
                for (int i = 0; i < Objectives.Length; i++)
                    ObjectiveEntries[i] = new TutorialObjectiveEntry(Objectives[i]);
            }

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(ProgressKey))
                ProgressKey = System.Guid.NewGuid().ToString("N");

            if (ObjectiveEntries == null) return;
            var keys = new System.Collections.Generic.HashSet<string>();
            foreach (TutorialObjectiveEntry entry in ObjectiveEntries)
                entry?.EnsureUniqueKey(keys);
        }
#endif
    }
}
