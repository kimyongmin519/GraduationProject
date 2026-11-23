using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class ClimbingNavAgentRenderer : NavAgentRenderer
    {
        private EnemyClimbModule _climbModule;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _climbModule = owner.GetModule<EnemyClimbModule>();
        }

        protected override void Update()
        {
            if (IsControllingVerticalMovement)
            {
                base.Update();
                return;
            }

            if (!_climbModule.UpdateClimb())
                base.Update();
        }

        protected override void ApplyRootMotion()
        {
            if (IsControllingVerticalMovement)
            {
                base.ApplyRootMotion();
                return;
            }

            if (_climbModule.IsClimbing)
            {
                _climbModule.ApplyClimbRootMotion(Animator.deltaPosition);
                return;
            }

            base.ApplyRootMotion();
        }
    }
}
