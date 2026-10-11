using System;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "CanUseAnySkill", story: "[Enemy] can use any skill to [TargetGameObject]", category: "Conditions", id: "07eaa3dc759a436ca187eec900e9fe81")]
    public partial class CanUseAnySkillCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        public override bool IsTrue()
        {
            if (Enemy?.Value == null || Enemy.Value.SkillModule == null) return false;

            return Enemy.Value.SkillModule.CanUseAnySkill(TargetGameObject?.Value);
        }
    }
}
