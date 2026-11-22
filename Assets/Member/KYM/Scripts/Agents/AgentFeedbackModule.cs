using GGMLib.CoreLibrary;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentFeedbackModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [Header("피드백들")]
        [SerializeField] private FeedbackPlayer hitFeedbacks;
        [SerializeField] private FeedbackPlayer additiveHitFeedbacks;
        [SerializeField] private FeedbackPlayer deathFeedbacks;
        private Agent _agent;
        private StunGaugeModule _stunGauge;

        public void Initialize(ModuleOwner owner)
        {
            _agent = owner as Agent;
            _stunGauge = owner.GetModule<StunGaugeModule>();
            Debug.Assert(_agent != null, "AgentFeedbackModule은 Agent 전용 모듈입니다!");
        }

        public void AfterInit()
        {
            _agent.OnHit.AddListener(HandleHit);
            _agent.OnDeath.AddListener(HandleDeath);

            if (_stunGauge != null)
                _stunGauge.OnHitReactionRequested += HandleHitReactionRequested;
        }

        private void HandleHitReactionRequested(HitReactionType reaction, DamageData damage)
        {
            if (!_agent.CanApplyHitReaction || additiveHitFeedbacks == null) return;

            if (reaction == HitReactionType.Additive)
                additiveHitFeedbacks.PlayAllFeedbacks();
            else
                additiveHitFeedbacks.StopAllFeedbacks();
        }

        private void HandleHit()
        {
            if (hitFeedbacks != null) hitFeedbacks.PlayAllFeedbacks();
        }

        private void HandleDeath()
        {
            if (additiveHitFeedbacks != null)
                additiveHitFeedbacks.StopAllFeedbacks();

            if (deathFeedbacks != null) deathFeedbacks.PlayAllFeedbacks();
        }

        private void OnDestroy()
        {
            if (_agent == null) return;
            _agent.OnHit.RemoveListener(HandleHit);
            _agent.OnDeath.RemoveListener(HandleDeath);

            if (_stunGauge != null)
                _stunGauge.OnHitReactionRequested -= HandleHitReactionRequested;
        }
    }
}
