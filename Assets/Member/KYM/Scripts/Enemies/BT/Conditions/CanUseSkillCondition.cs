using System;
using Member.KYM.Scripts.Enemies.Boss;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "CanUseSkill", story: "[Enemy] can use [SkillNumber] to [TargetGameObject]", category: "Conditions", id: "1f590e110881d97bf664ff342a13b1db")]
    public partial class CanUseSkillCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<int> SkillNumber;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        public override bool IsTrue()
        {
            if (Enemy.Value == null || SkillNumber.Value < 0 || TargetGameObject.Value == null)
            {
                Debug.LogWarning("잘못된 값이 할당되어 있습니다. 조건이 항상 false를 반환합니다. CanUseSkillCondition");
                return false;
            }

            BossPhaseModule phases = Enemy.Value.GetModule<BossPhaseModule>();
            if (phases != null && !phases.AllowsSkill(SkillNumber.Value)) return false;
            return Enemy.Value.SkillModule != null
                && Enemy.Value.SkillModule.CanUseSkill(SkillNumber.Value, TargetGameObject.Value);
        }
    }
}
