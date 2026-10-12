using System;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    [Serializable]
    public class CombatSkillEntry
    {
        public int skillIndex;

        public float minPreferredDistance;
        public float maxPreferredDistance;

        [Min(0f)]
        public float weight = 1f;
    }
    
    [CreateAssetMenu(fileName = "Enemy combat profile", menuName = "KymSO/Agent/Enemy combat profile", order = 0)]
    public class EnemyCombatProfileSO : ScriptableObject
    {
        public CombatSkillEntry[] skills;
    }
}
