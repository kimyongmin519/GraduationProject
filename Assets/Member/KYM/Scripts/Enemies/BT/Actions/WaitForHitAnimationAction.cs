using System;
using Member.KYM.Scripts.CombatSystem;
using Unity.Behavior;
using Unity.Properties;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Wait For Hit Animation", story: "[Enemy] wait for hit [Clip] animation end at [Layer]", category: "Action/Combat", id: "ab81e1577bb448a4ad581863aed52167")]
    public partial class WaitForHitAnimationAction : WaitForAnimationAction
    {
        private IVerticalRootMotionMover _verticalMover;
        private bool _previousVerticalRootMotion;

        protected override Status OnStart()
        {
            _verticalMover = null;

            Status status = base.OnStart();
            if (status != Status.Running) return status;

            _verticalMover = Enemy.Value.NavMovement as IVerticalRootMotionMover;
            if (_verticalMover == null) return Status.Failure;

            _previousVerticalRootMotion = _verticalMover.UseVerticalRootMotion;

            bool isHeavyHit = Enemy.Value.ActionData.HitReaction == HitReactionType.HeavyHit;
            _verticalMover.SetVerticalRootMotion(isHeavyHit);

            return Status.Running;
        }

        protected override void OnEnd()
        {
            base.OnEnd();

            if (_verticalMover != null)
                _verticalMover.SetVerticalRootMotion(_previousVerticalRootMotion);
        }
    }
}
