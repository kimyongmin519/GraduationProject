using System;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "Health Ratio", story: "[Enemy] health ratio [Operator] [Threshold]", category: "Conditions", id: "2d0d47226c2e4942971f07425b79cac9")]
    public partial class HealthRatioCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [Comparison(comparisonType: ComparisonType.All)]
        [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
        [Tooltip("체력 비율 기준값. 0.5는 최대 체력의 50%를 의미한다.")]
        [SerializeReference] public BlackboardVariable<float> Threshold = new(0.5f);

        public override bool IsTrue()
        {
            if (Enemy.Value == null || Enemy.Value.Health.MaxHealth <= 0f) return false;

            float ratio = Enemy.Value.Health.CurrentHealth / Enemy.Value.Health.MaxHealth;
            float threshold = Threshold.Value;

            return Operator.Value switch
            {
                ConditionOperator.Equal => Mathf.Approximately(ratio, threshold),
                ConditionOperator.NotEqual => !Mathf.Approximately(ratio, threshold),
                ConditionOperator.Greater => ratio > threshold,
                ConditionOperator.Lower => ratio < threshold,
                ConditionOperator.GreaterOrEqual => ratio >= threshold,
                ConditionOperator.LowerOrEqual => ratio <= threshold,
                _ => false
            };
        }
    }
}
