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
    }
}
