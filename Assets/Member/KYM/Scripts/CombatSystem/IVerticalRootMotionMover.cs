using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public interface IVerticalRootMotionMover
    {
        bool UseVerticalRootMotion { get; }

        void SetVerticalRootMotion(bool active);
        void ApplyVerticalRootMotion(Vector3 deltaPosition);
    }
}
