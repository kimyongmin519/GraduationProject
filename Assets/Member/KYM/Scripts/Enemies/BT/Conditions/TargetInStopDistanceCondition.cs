using System;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "TargetInStopDistance", story: "[Enemy] check [TargetGameObject] in stopDistance", category: "Conditions", id: "6faeaaefeee62134d17f46c6f9ac4c2c")]
    public partial class TargetInStopDistanceCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        public override bool IsTrue()
        {
            if (Enemy.Value == null || TargetGameObject.Value == null)
            {
                Debug.LogError("Enemy 또는 TargetGameObject가 할당되지 않았습니다. 조건이 항상 false를 반환합니다.");
                return false;
            }

            float stopDistance = Enemy.Value.EnemyData.StopDistance;
            float targetDistance = Vector3.Distance(Enemy.Value.transform.position, TargetGameObject.Value.transform.position);

            return targetDistance <= stopDistance;
        }

    }
}
