using System;
using Member.KYM.Scripts.CombatSystem;
using Unity.Behavior;
using Unity.Properties;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Wait For Knockdown", story: "[Enemy] wait for knockdown [Clip] and landing at [Layer]", category: "Action/Combat", id: "7fe27ed5a8e34678bf1e04744e6d640a")]
    public partial class WaitForKnockdownAction : WaitForAnimationAction
    {
        private IVerticalRootMotionMover _verticalMover;
        private bool _isAnimationEnd;

        protected override Status OnStart()
        {
            _verticalMover = null;
            _isAnimationEnd = false;
            Status status = base.OnStart();
            if (status != Status.Running) return status;

            _verticalMover = Enemy.Value.NavMovement as IVerticalRootMotionMover;
            if (_verticalMover == null) return Status.Failure;

            _verticalMover.SetVerticalRootMotion(true);
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (!_isAnimationEnd)
            {
                if (base.OnUpdate() != Status.Success) return Status.Running;

                _isAnimationEnd = true;
                _verticalMover.SetVerticalRootMotion(false);
            }

            return _verticalMover.VerticalMode == VerticalMovementMode.Normal
                ? Status.Success : Status.Running;
        }

        protected override void OnEnd()
        {
            base.OnEnd();
            if (_verticalMover != null)
                _verticalMover.SetVerticalRootMotion(false);
        }
    }
}
