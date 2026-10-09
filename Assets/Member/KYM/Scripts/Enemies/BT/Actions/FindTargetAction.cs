using System;
using Member.KYM.Scripts.Agents;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "FindTarget", story: "[Enemy] find [TargetGameObject]", category: "Action/Combat", id: "2b7f6ade990b2a4efc1d019b779bc765")]
    public partial class FindTargetAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        protected override Status OnStart()
        {
            //이미 적을 감지했거나 값들이 잘못들어가 있으면 Fail
            if(Enemy.Value == null || Enemy.Value.Sensor == null)
                return Status.Failure;

            if(TargetGameObject.Value != null)
                return Status.Success;

            AgentSensor sensor = Enemy.Value.Sensor;

            int detectCount = sensor.FindTargetsInRadius(Enemy.Value.EnemyData.DetectRadius);
            if(detectCount <= 0) return Status.Failure;


            for (int i = 0; i < detectCount; i++)
            {
                Transform findTarget = sensor.ColliderResults[i].transform;
                if (!sensor.IsTargetInViewAngle(findTarget, Enemy.Value.EnemyData.ViewAngle))
                    continue; //시야각 안에 없다면 실패
                if(!sensor.IsTargetIsInSight(findTarget))
                    continue; //시야에 장애물이 있다면 실패

                TargetGameObject.Value = findTarget.gameObject;
                break;
            }

            return TargetGameObject.Value == null ? Status.Failure : Status.Success;
        }
    }
}

