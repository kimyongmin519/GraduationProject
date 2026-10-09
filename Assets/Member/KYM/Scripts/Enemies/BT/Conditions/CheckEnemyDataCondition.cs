using System;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "CheckEnemyData", story: "[Enemy] to [Target] distance [Operator] [Field]", category: "Conditions", id: "410ec4c773558efd08aaaae078219cb1")]
    public partial class CheckEnemyDataCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> Target;
        [Comparison(comparisonType: ComparisonType.All)]
        [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
        [SerializeReference] public BlackboardVariable<EnemyDataField> Field;

        public override bool IsTrue()
        {
            if (Enemy.Value == null || Target.Value == null)
            {
                Debug.LogWarning("CheckEnemy distance condition : 값이 할당되지 않아 항상 false");
                return false;
            }

            float distance = Vector3.Distance(Enemy.Value.transform.position, Target.Value.transform.position);
            float threshold = Enemy.Value.EnemyData.GetFieldValue(Field.Value); //해당 필드의 값을 가져온다.

            return Operator.Value switch
            {
                ConditionOperator.Equal => Mathf.Approximately(distance, threshold),
                ConditionOperator.NotEqual => !Mathf.Approximately(distance, threshold),
                ConditionOperator.Greater => distance > threshold,
                ConditionOperator.Lower => distance < threshold,
                ConditionOperator.GreaterOrEqual => distance >= threshold,
                ConditionOperator.LowerOrEqual => distance <= threshold,
                _ => false
            };
        }

    }
}
