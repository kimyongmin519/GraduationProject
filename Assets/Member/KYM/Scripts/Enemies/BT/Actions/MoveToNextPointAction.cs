using System;
using Member.KYM.Scripts.Enemies.Navigation;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "MoveToNextPoint", story: "[Enemy] move to point", category: "Action/Navigation", id: "a9d752e1e8d4c7e1c5dd417668a85279")]
    public partial class MoveToNextPointAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

        private INavMovement _navMovement;

        protected override Status OnStart()
        {
            if(Enemy.Value == null || Enemy.Value.NavMovement == null || Enemy.Value.StageWayPoints == null)
                return Status.Failure;

            _navMovement = Enemy.Value.NavMovement;
            WayPoints stageWayPoints = Enemy.Value.StageWayPoints;

            int index = Enemy.Value.CurrentWayPoint;

            index = index < 0 ? stageWayPoints.GetClosestPointIndexFromPosition(Enemy.Value.transform.position)
                    : stageWayPoints.GetNextWayPoint(index);

            if(index < 0) return Status.Failure;

            Enemy.Value.CurrentWayPoint = index; //갱신

            WayPoint targetPoint = stageWayPoints[index];
            _navMovement.SetDestination(targetPoint.Position);
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (_navMovement.IsArrived)
            {
                return Status.Success;
            }

            return Status.Running;
        }
    }
}

