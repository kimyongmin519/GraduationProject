using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "ChaseToTarget", story: "[Enemy] chase to [TargetGameObject]", category: "Action/Navigation", id: "ff0aca5113e1f246f6424d3561654136")]
    public partial class ChaseToTargetAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        private Vector3 _destination;
        private INavMovement _navMovement;

        protected override Status OnStart()
        {
            if (Enemy.Value == null || TargetGameObject.Value == null || Enemy.Value.NavMovement == null)
                return Status.Failure;

            _destination = TargetGameObject.Value.transform.position;
            _navMovement = Enemy.Value.NavMovement;
            _navMovement.SetDestination(_destination);
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if(TargetGameObject.Value == null) //쫒던 적이 사망하면.
                return Status.Failure;

            Vector3 newDestination = TargetGameObject.Value.transform.position;
            float delta = Vector3.Distance(_destination, newDestination);
            if (delta > 1f)
            {
                _destination = newDestination;
                _navMovement.SetDestination(_destination);
            }

            return _navMovement.IsArrived ? Status.Success  : Status.Running; //running이다 Fail아니야.
        }

    }
}

