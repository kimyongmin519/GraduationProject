using System;
using Member.KYM.Scripts.CombatSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "ProcessHit", story: "[Enemy] hit from [TargetGameObject]", category: "Action/Combat", id: "7eca7eb5a279fbfd9e7d3d35a363a4e5")]
    public partial class ProcessHitAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        private ActionDataModule _actionData;
        protected override Status OnStart()
        {
            if(Enemy.Value == null || Enemy.Value.ActionData == null)
                return Status.Failure;

            _actionData = Enemy.Value.ActionData;
            TargetGameObject.Value = _actionData.Attacker.gameObject;

            RotateToTarget();

            return Status.Success;
        }

        private void RotateToTarget()
        {
            Vector3 direction = _actionData.HitNormal;
            direction.y = 0;
            Enemy.Value.transform.rotation = Quaternion.LookRotation(direction.normalized);
        }
    }
}

