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

        [Header("사용 가능한 체력 비율")]
        [Range(0f, 1f)] public float minHealthRatio = 0f;
        [Range(0f, 1f)] public float maxHealthRatio = 1f;

        [Min(0f)]
        public float weight = 1f;

        public bool IsHealthInRange(float healthRatio)
        {
            return healthRatio >= minHealthRatio && healthRatio <= maxHealthRatio;
        }
    }
    
    [CreateAssetMenu(fileName = "Enemy combat profile", menuName = "KymSO/Agent/Enemy combat profile", order = 0)]
    public class EnemyCombatProfileSO : ScriptableObject
    {
        public CombatSkillEntry[] skills;
    }
}
