using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    [Serializable]
    public class WeaponAttackEntry
    {
        public WeaponAttackType attackType;
        public WeaponAttackDataSO attackData;
    }
    
    [CreateAssetMenu(fileName = "Weapon data", menuName = "KymSO/Combat/Weapon data", order = 30)]
    public class WeaponDataSO : ScriptableObject
    {
        [field:SerializeField] public WeaponType WeaponType { get; private set; }
        [field: SerializeField] public string WeaponName { get; private set; }
        
        [field:SerializeField] public WeaponAttackEntry[] Attacks { get; private set; }
    }
}