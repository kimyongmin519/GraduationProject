using System;
using Member.KYM.Scripts.CombatSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "RotateWithAnimation", story: "[Enemy] turn with animation to [TargetGameObject]", category: "Action/Combat", id: "c351bc85aba84f0e858a38e6ec501961")]
    public partial class RotateWithAnimationAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;
        [SerializeReference] public BlackboardVariable<float> AngleTolerance = new(5f);
        [SerializeReference] public BlackboardVariable<float> MaxDuration = new(5f);

        private INavMovement _movement;
        private IKnockbackable _knockback;
        private NavAgentRenderer _renderer;
        private float _startTime;

        protected override Status OnStart()
        {
            if (Enemy?.Value == null || TargetGameObject?.Value == null || Enemy.Value.IsDead)
                return Status.Failure;
            _movement = Enemy.Value.NavMovement;
            _knockback = Enemy.Value.GetModule<IKnockbackable>();
            _renderer = Enemy.Value.GetModule<NavAgentRenderer>();
            if (_movement == null || _renderer == null || !_renderer.isActiveAndEnabled
                || !_renderer.HasTurnAnimations) return Status.Failure;
            _startTime = Time.time;
            if (!_movement.BeginTurn(TargetGameObject.Value.transform, AngleTolerance.Value)) return Status.Failure;
            return _movement.IsTurning ? Status.Running : Status.Success;
        }

        protected override Status OnUpdate()
        {
            if (Enemy.Value == null || Enemy.Value.IsDead || TargetGameObject.Value == null
                || !_renderer.isActiveAndEnabled || _knockback is { IsKnockbackActive: true }) return Status.Failure;
            if (!_movement.IsTurning)
            {
                Vector3 direction = TargetGameObject.Value.transform.position - Enemy.Value.transform.position;
                direction.y = 0f;
                float angle = Vector3.Angle(Enemy.Value.transform.forward, direction);
                return angle <= Mathf.Clamp(AngleTolerance.Value, 0.1f, 45f) ? Status.Success : Status.Failure;
            }
            return Time.time - _startTime >= Mathf.Max(0.1f, MaxDuration.Value) ? Status.Failure : Status.Running;
        }

        protected override void OnEnd()
        {
            _movement?.CancelTurn();
        }
    }
}
