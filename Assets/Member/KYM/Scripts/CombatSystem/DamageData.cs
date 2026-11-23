using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public struct DamageData
    {
        public float DamageAmount;
        public float AttackStrength;
        public Vector3 HitPoint;
        public Vector3 HitNormal;
        public ModuleOwner Attacker;
        public bool IsCritical;
        public Vector2 KnockbackForce;
        public float KnockbackDuration;
        public Vector3 KnockbackDirection;

        public DamageData(float damageAmount, Vector3 hitPoint, Vector3 hitNormal, ModuleOwner attacker, bool isCritical)
        {
            DamageAmount = damageAmount;
            AttackStrength = 0f;
            HitPoint = hitPoint;
            HitNormal = hitNormal;
            Attacker = attacker;
            IsCritical = isCritical;
            KnockbackForce = Vector2.zero;
            KnockbackDuration = 0f;
            KnockbackDirection = Vector3.zero;
        }
    }
}
