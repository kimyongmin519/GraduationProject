using System;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Select Hit Animation", story: "[Enemy] select hit animation from [Light], [Heavy], [Launch] into [Result]", category: "Action/Animation", id: "02a49b8b866340448d0b23dcf22f6d24")]
    public partial class SelectHitAnimationAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Light;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Heavy;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Launch;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Result;

        protected override Status OnStart()
        {
            if (Enemy.Value == null) return Status.Failure;

            Result.Value = Enemy.Value.ActionData.HitReaction switch
            {
                HitReactionType.Light => Light.Value,
                HitReactionType.Heavy => Heavy.Value,
                HitReactionType.Launch => Launch.Value,
                _ => null
            };

            return Result.Value != null ? Status.Success : Status.Failure;
        }
    }
}
