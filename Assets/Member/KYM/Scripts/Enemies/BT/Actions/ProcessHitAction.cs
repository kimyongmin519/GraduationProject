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

        protected override Status OnStart()
        {
            AbstractEnemy enemy = Enemy.Value;
            if (enemy == null || enemy.ActionData == null || enemy.ActionData.Attacker == null)
                return Status.Failure;

            Transform attacker = enemy.ActionData.Attacker.transform;
            TargetGameObject.Value = attacker.gameObject;
            if (enemy.IsDead) return Status.Success;

            Vector3 direction = attacker.position - enemy.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                enemy.transform.rotation = Quaternion.LookRotation(direction);

            return Status.Success;
        }
    }
}

