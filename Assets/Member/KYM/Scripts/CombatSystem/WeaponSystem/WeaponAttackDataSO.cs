using System;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    [Serializable]
    public class AttackStepData
    {
        public AnimParamSO animationParam;
        public SoundClipSO hitSound;
        [Min(0f)] public float damageMultiplier = 1f;
        [Min(0f)] public float attackStrengthMultiplier = 1f;
        [Tooltip("공격자 기준 공격 방향입니다. Y가 양수면 올려치기, 음수면 내려치기입니다.")]
        public Vector3 impactDirection = Vector3.forward;
        public Vector2 knockbackForce;
        public float knockbackDuration;
    }
    
    [CreateAssetMenu(fileName = "Weapon attack data", menuName = "KymSO/Combat/Weapon attack data", order = 31)]
    public class WeaponAttackDataSO : ScriptableObject
    {
        [field: SerializeField] public AttackStepData[] AttackSteps { get; private set; }
    }
}
