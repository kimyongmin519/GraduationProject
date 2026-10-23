using GGMLib.ModuleSystems;
using Member.PJM.Scripts.Actor.Stat;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    public readonly struct WeaponAttackSelection
    {
        public float BaseDamage { get; }
        public WeaponAttackDataSO AttackData { get; }

        public WeaponAttackSelection(Object weaponIdentity, float baseDamage, WeaponAttackDataSO attackData)
        {
            BaseDamage = baseDamage;
            AttackData = attackData;
        }

        public DamageData CreateDamage(AttackStepData step, ModuleOwner attacker, Vector3 direction)
        {
            direction.y = 0f;
            return new DamageData
            {
                DamageAmount = Mathf.Max(0f, BaseDamage) * Mathf.Max(0f, step.damageMultiplier),
                Attacker = attacker,
                KnockbackForce = step.knockbackForce,
                KnockbackDuration = Mathf.Max(0f, step.knockbackDuration),
                KnockbackDirection = direction.normalized
            };
        }
        
        /// <summary>
        /// 스탯을 사용하는 경우
        /// </summary>
        public DamageData CreateDamage(AttackStepData step, ModuleOwner attacker, Vector3 direction,
                            float finalDamage)
        {
            direction.y = 0f;
            return new DamageData
            {
                DamageAmount = Mathf.Max(0f, finalDamage) * Mathf.Max(0f, step.damageMultiplier),
                Attacker = attacker,
                KnockbackForce = step.knockbackForce,
                KnockbackDuration = Mathf.Max(0f, step.knockbackDuration),
                KnockbackDirection = direction.normalized
            };
        }
    }
}
