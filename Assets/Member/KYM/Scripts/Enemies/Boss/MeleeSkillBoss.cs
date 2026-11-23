

using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Enemies.Boss
{
    public class MeleeSkillBoss : AbstractEnemy
    {
        [FormerlySerializedAs("hitParam")]
        [SerializeField] private AnimParamSO addtiveHitParam;
    }
}
