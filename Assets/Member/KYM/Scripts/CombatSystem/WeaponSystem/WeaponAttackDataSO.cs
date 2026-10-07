using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    [Serializable]
    public class AttackStepData
    {
        public AnimParamSO animationParam;
        public float damageMultiplier;
        public Vector2 knockbackForce;
        public float knockbackDuration;
    }
    
    [CreateAssetMenu(fileName = "Weapon attack data", menuName = "KymSO/Combat/Weapon attack data", order = 31)]
    public class WeaponAttackDataSO : ScriptableObject
    {
        [field: SerializeField] public AttackStepData[] AttackSteps { get; private set; }
    }
}