using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "StopAgent", story: "Stop [Enemy]", category: "Action/Navigation", id: "001acd6c4d719021fb80ed2a9d6c97d7")]
    public partial class StopAgentAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

        protected override Status OnStart()
        {
            if(Enemy.Value == null || Enemy.Value.NavMovement == null)
                return Status.Failure;

            Enemy.Value.NavMovement.NavAgent.ResetPath();
            return Status.Success;
        }
    }
}

