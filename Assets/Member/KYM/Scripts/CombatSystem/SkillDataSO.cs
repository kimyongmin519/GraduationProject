using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public enum SkillDamageType
    {
        Physical,
        Magical,
    }
    
    [CreateAssetMenu(fileName = "Skill data", menuName = "KymSO/Agent/Skill data", order = 25)]
    public class SkillDataSO : ScriptableObject
    {
        public int skillIndex;
        public string skillName;
        public float cooldown;
        public float skillRange = 1f;
        public SkillDamageType damageType;
        public float baseDamage;
        public float damageMultiplier = 1f;
        [Min(0f)] public float attackStrength;
        [Tooltip("공격자 기준 공격 방향입니다. Y가 양수면 올려치기, 음수면 내려치기입니다.")]
        public Vector3 impactDirection = Vector3.forward;
    }
}
