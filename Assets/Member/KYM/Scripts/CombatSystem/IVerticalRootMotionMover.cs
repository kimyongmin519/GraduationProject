using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public interface IVerticalRootMotionMover
    {
        VerticalMovementMode VerticalMode { get; }
        bool UseVerticalRootMotion { get; }

        void SetVerticalRootMotion(bool active);
        void ApplyVerticalRootMotion(Vector3 deltaPosition);
    }
}
