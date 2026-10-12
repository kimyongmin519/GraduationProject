using System;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "IsUsingSkill", story: "[Enemy] is using any skill / reverse: [Reverse]", category: "Conditions", id: "6c50ea1cb58649258a84359cd00b8e681")]
    public partial class IsUsingSkillCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<bool> Reverse;

        public override bool IsTrue()
        {
            return Enemy.Value.SkillModule.IsUsingSkill ^ Reverse; //XOR 비트 연산
        }
    }
}
