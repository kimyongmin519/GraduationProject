using System;
using Member.KYM.Scripts.CombatSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "active ragdoll", story: "Ragdoll to [Enemy] with [Force]", category: "Action/Combat", id: "c0fc94b81e3f51358e52dfc868c3e0b3")]
    public partial class ActiveRagdollAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<float> Force = new(500f);

        protected override Status OnStart()
        {
            if (Enemy.Value == null) return Status.Failure;

            //한번만 쓸꺼라서 캐싱하지 않고 필요할 때 가져온다.
            RagdollController ragdoll = Enemy.Value.GetModule<RagdollController>();

            if (ragdoll == null)
                return Status.Failure;

            ActionDataModule actionData = Enemy.Value.ActionData;
            Vector3 hitPoint = actionData != null ? actionData.HitPoint : Enemy.Value.transform.position;
            Vector3 hitNormal = actionData != null ? actionData.HitNormal : Vector3.forward;

            //만약 마지막으로 맞은 힘도 ActionData를 통해 받고 싶다면 그렇게 해도 된다.

            ragdoll.EnableRagdoll(hitPoint, hitNormal, Force.Value);

            return Status.Success;
        }
    }
}

