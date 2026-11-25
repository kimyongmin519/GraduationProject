using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    [DisallowMultipleComponent]
    public class AgentDamageTextRequester : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolItemSO damageTextItem;
        [SerializeField] private Vector3 positionOffset = new(0f, 0.25f, 0f);

        private Agent _agent;

        private void Awake()
        {
            _agent = GetComponentInParent<Agent>();
            Debug.Assert(_agent != null, "데미지 텍스트 요청자는 Agent 또는 그 자식에 있어야 합니다.");
        }

        private void OnEnable()
        {
            _agent.OnDamageReceived += HandleDamageReceived;
        }

        private void OnDisable()
        {
            _agent.OnDamageReceived -= HandleDamageReceived;
        }

        private void HandleDamageReceived(DamageDataContext damage)
        {
            if (damage.DamageAmount <= 0f) return;

            createChannel.RaiseEvent(CreateEvents.ShowDamageText.InitData(
                damageTextItem, damage.HitPoint + positionOffset,
                damage.DamageAmount, damage.Attacker));
        }
    }
}
