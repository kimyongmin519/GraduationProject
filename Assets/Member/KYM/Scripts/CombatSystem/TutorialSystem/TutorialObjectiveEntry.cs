using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [Serializable]
    public class TutorialObjectiveEntry //해당하는 오브젝티브의 고유 GUID를 부여해 저장할 것이다.
    {
        [field:SerializeField] public string ProgressKey { get; private set; }
        [field:SerializeField] public TutorialObjectiveDataSO Data {get; private set;}

        public TutorialObjectiveEntry(TutorialObjectiveDataSO data)
        {
            ProgressKey = Guid.NewGuid().ToString("N");
            Data = data;
        }

#if UNITY_EDITOR
        public void EnsureUniqueKey(System.Collections.Generic.HashSet<string> keys)
        {
            if (string.IsNullOrEmpty(ProgressKey) || !keys.Add(ProgressKey))
            {
                ProgressKey = Guid.NewGuid().ToString("N");
                keys.Add(ProgressKey);
            }
        }
#endif
    }
}
