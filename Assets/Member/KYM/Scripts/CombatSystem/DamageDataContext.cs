using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public struct DamageDataContext
    {
        public float DamageAmount;
        public float AttackStrength;
        public Vector3 ImpactDirection;
        public Vector3 HitPoint;
        public Vector3 HitNormal;
        public ModuleOwner Attacker;
        public bool IsCritical;
        public Vector2 KnockbackForce;
        public float KnockbackDuration;
        public Vector3 KnockbackDirection;
        public float AttackRange;
        public WeaponAttackType? AttackType;

        public DamageDataContext(float damageAmount, Vector3 hitPoint, Vector3 hitNormal, ModuleOwner attacker, bool isCritical)
        {
            DamageAmount = damageAmount;
            AttackStrength = 0f;
            ImpactDirection = Vector3.zero;
            HitPoint = hitPoint;
            HitNormal = hitNormal;
            Attacker = attacker;
            IsCritical = isCritical;
            KnockbackForce = Vector2.zero;
            KnockbackDuration = 0f;
            KnockbackDirection = Vector3.zero;
            AttackRange = 0f;
            AttackType = null;
        }
    }
}
