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

        private bool _needsDestination;

        protected override Status OnStart()
        {
            if (Enemy.Value == null || Enemy.Value.NavMovement == null)
                return Status.Failure;

            _navMovement = Enemy.Value.NavMovement;
            _needsDestination = true;
            return OnUpdate();
        }

        protected override Status OnUpdate()
        {
            var navAgent = _navMovement.NavAgent;
            if (navAgent.isOnOffMeshLink && !navAgent.autoTraverseOffMeshLink)
            {
                _needsDestination = true;
                return Status.Running;
            }

            if (TargetGameObject.Value == null)
                return Status.Failure;

            Vector3 newDestination = TargetGameObject.Value.transform.position;
            if (_needsDestination || Vector3.Distance(_destination, newDestination) > 0.5f)
            {
                _destination = newDestination;
                _needsDestination = false;
                _navMovement.SetDestination(_destination);
                return Status.Running;
            }

            return _navMovement.IsArrived ? Status.Success : Status.Running;
        }

    }
}

