using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "RotateTo", story: "[Enemy] rotate to [TargetGameObject]", category: "Action/Combat", id: "65161e42ab3b78f6a93cdf2bb6da41f5")]
    public partial class RotateToAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        [SerializeReference] public BlackboardVariable<float> RotateSpeed = new(10f);
        [SerializeReference] public BlackboardVariable<float> RotateDuration = new(0.4f);

        private const float AngleTolerance = 5f;
        private float _startTime;

        protected override Status OnStart()
        {
            if (Enemy.Value == null || TargetGameObject.Value == null)
                return Status.Failure;

            _startTime = Time.time;
            return IsFacingTarget(out _) ? Status.Success : Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (Enemy.Value == null || TargetGameObject.Value == null)
                return Status.Failure;

            if (Time.time >= _startTime + RotateDuration.Value || IsFacingTarget(out Vector3 direction))
                return Status.Success;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Enemy.Value.transform.rotation = Quaternion.Lerp(
                Enemy.Value.transform.rotation, targetRotation, RotateSpeed.Value * Time.deltaTime);

            return Status.Running;
        }

        private bool IsFacingTarget(out Vector3 direction)
        {
            Transform enemy = Enemy.Value.transform;
            direction = TargetGameObject.Value.transform.position - enemy.position;
            direction.y = 0f;
            return direction.sqrMagnitude < 0.0001f || Vector3.Angle(enemy.forward, direction) <= AngleTolerance;
        }
    }
}

