using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public interface ISmoothRotateMover
    {
        bool IsSmoothRotating { get; }

        // duration 동안 타깃을 추적하고, 취소할 때까지 회전 제어를 유지한다.
        bool BeginSmoothRotate(Transform target, float rotateSpeed, float duration);
        void CancelSmoothRotate();
    }
}
