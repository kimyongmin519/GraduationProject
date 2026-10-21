using GGMLib.CoreLibrary;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentFeedbackModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [Header("피드백들")]
        [SerializeField] private FeedbackPlayer hitFeedbacks;
        [SerializeField] private FeedbackPlayer deathFeedbacks;
        private Agent _agent;

        public void Initialize(ModuleOwner owner)
        {
            _agent = owner as Agent;
            Debug.Assert(_agent != null, "AgentFeedbackModule은 Agent 전용 모듈입니다!");
        }

        public void AfterInit()
        {
            _agent.OnHit.AddListener(HandleHit);
            _agent.OnDeath.AddListener(HandleDeath);
        }

        private void HandleHit()
        {
            if (hitFeedbacks != null) hitFeedbacks.PlayAllFeedbacks();
        }

        private void HandleDeath()
        {
            if (deathFeedbacks != null) deathFeedbacks.PlayAllFeedbacks();
        }

        private void OnDestroy()
        {
            if (_agent == null) return;
            _agent.OnHit.RemoveListener(HandleHit);
            _agent.OnDeath.RemoveListener(HandleDeath);
        }
    }
}
