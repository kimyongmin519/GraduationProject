using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public interface IKnockbackable
    {
        bool IsKnockbackActive { get; }
        // 수평 방향, 초당 이동 거리, 지속 시간(초). 재호출 시 기존 넉백을 교체한다.
        void ApplyKnockback(Vector3 direction, float speed, float duration);
    }
}