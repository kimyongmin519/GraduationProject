using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "Clip Compare", story: "[Enemy] clip [Operator] [Target]", category: "Conditions", id: "65af5f28907d4d5c6b855cd93c486e03")]
    public partial class ClipCompareCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [Comparison(comparisonType: ComparisonType.Boolean)]
        [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Target;

        public override bool IsTrue()
        {
            if (Enemy.Value == null || Enemy.Value.AgentRenderer == null)
                return false;

            Animator animator = Enemy.Value.AgentRenderer.Animator;
            AnimatorStateInfo stateInfo;
            if (animator.IsInTransition(0))
            {
                stateInfo = animator.GetNextAnimatorStateInfo(0);
            }
            else
            {
                stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            }

            return Operator.Value switch {
                ConditionOperator.Equal => stateInfo.shortNameHash == Target.Value.ParamHash,
                ConditionOperator.NotEqual => stateInfo.shortNameHash != Target.Value.ParamHash,
                _ => false
            };
        }

    }
}
