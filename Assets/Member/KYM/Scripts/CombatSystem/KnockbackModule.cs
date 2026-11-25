using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class KnockbackModule : MonoBehaviour, IModule, IAfterInitModule
    {
        private Agent _agent;
        private IKnockbackable _mover;

        public void Initialize(ModuleOwner owner)
        {
            _agent = owner as Agent;
            _mover = owner.GetModule<IKnockbackable>();

            Debug.Assert(_agent != null, "KnockbackModule은 Agent 전용 모듈입니다.");
            Debug.Assert(_mover != null,
                "KnockbackModule에는 IKnockbackable 이동 모듈이 필요합니다.");
        }

        public void AfterInit()
        {
            _agent.OnDamageReceived += HandleDamageReceived;
        }

        private void HandleDamageReceived(DamageDataContext damageDataContext)
        {
            if (!isActiveAndEnabled || !_agent.CanApplyHitReaction) return;

            float speed = damageDataContext.KnockbackForce.x;
            float duration = damageDataContext.KnockbackDuration;
            if (speed <= 0f || duration <= 0f) return;

            // HitNormal은 피해 대상에서 공격자를 향하므로 반대로 밀어낸다.
            Vector3 direction = -damageDataContext.HitNormal;
            direction.y = 0f;

            if (direction.sqrMagnitude == 0f)
            {
                direction = damageDataContext.KnockbackDirection;
                direction.y = 0f;
            }

            _mover.ApplyKnockback(direction, speed, duration);
        }

        private void OnDestroy()
        {
            if (_agent == null) return;

            _agent.OnDamageReceived -= HandleDamageReceived;
        }
    }
}
