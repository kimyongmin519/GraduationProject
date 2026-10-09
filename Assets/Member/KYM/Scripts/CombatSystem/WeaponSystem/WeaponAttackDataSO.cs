using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    [Serializable]
    public class AttackStepData
    {
        public AnimParamSO animationParam;
        [Min(0f)] public float damageMultiplier = 1f;
        public Vector2 knockbackForce;
        public float knockbackDuration;
    }
    
    [CreateAssetMenu(fileName = "Weapon attack data", menuName = "KymSO/Combat/Weapon attack data", order = 31)]
    public class WeaponAttackDataSO : ScriptableObject
    {
        [field: SerializeField] public AttackStepData[] AttackSteps { get; private set; }
        public bool IsValid
        {
            get
            {
                if (AttackSteps == null || AttackSteps.Length == 0) return false;
                foreach (AttackStepData step in AttackSteps)
                    if (step == null || step.animationParam == null) return false;
                return true;
            }
        }
    }
}
