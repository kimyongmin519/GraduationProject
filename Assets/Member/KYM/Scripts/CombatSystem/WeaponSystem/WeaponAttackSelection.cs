using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    public readonly struct WeaponAttackSelection
    {
        public float BaseDamage { get; }
        public float BaseAttackStrength { get; }
        public WeaponAttackDataSO AttackData { get; }

        public WeaponAttackSelection(Object weaponIdentity, float baseDamage, float baseAttackStrength, WeaponAttackDataSO attackData)
        {
            BaseDamage = baseDamage;
            BaseAttackStrength = baseAttackStrength;
            AttackData = attackData;
        }
    }
}
