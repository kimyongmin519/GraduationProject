using System;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    [Serializable]
    public class CombatSkillEntry
    {
        public int skillIndex;

        [Tooltip("스킬을 선택할 최소 거리입니다. 최대 거리는 해당 스킬 데이터의 사거리(skillRange)를 사용합니다.")]
        [Min(0f)] public float minPreferredDistance;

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
