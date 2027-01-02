using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    [DisallowMultipleComponent]
    public class AgentLimbTrailModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [Header("손발 잔상")]
        [SerializeField] private TrailRenderer trailPrefab;
        [SerializeField] private Transform[] trailPoints;

        private Agent _agent;
        private AgentTrigger _trigger;
        private AbstractSkillModule _skills;
        private TrailRenderer[] _trails;
        private bool _subscribed;
        private readonly HashSet<object> _requests = new();

        public void Initialize(ModuleOwner owner)
        {
            _agent = (Agent)owner;
            _trigger = owner.GetModule<AgentTrigger>();
            _skills = owner.GetModule<AbstractSkillModule>();
        }

        public void AfterInit()
        {
            if (enabled) Subscribe();
        }

        private void OnEnable()
        {
            if (_agent != null) Subscribe();
        }

        private void Subscribe()
        {
            if (_subscribed) return;
            _subscribed = true;
            _agent.OnDeath.AddListener(ResetTrails);
            _agent.OnHit.AddListener(StopLimbTrails);
            _trigger.OnAnimationEnd += StopLimbTrails;
            _skills.OnCurrentSkillEnd += StopLimbTrails;
            RefreshTrails();
        }

        // 애니메이션 이벤트가 끝나도 다른 상태나 스킬이 요청한 잔상은 유지한다.
        public void StartLimbTrails() => RequestLimbTrails(this);
        public void StopLimbTrails() => ReleaseLimbTrails(this);

        public void RequestLimbTrails(object source)
        {
            if (!_subscribed || _agent.IsDead) return;
            if (_requests.Add(source) && _requests.Count == 1)
                RefreshTrails();
        }

        public void ReleaseLimbTrails(object source)
        {
            if (_requests.Remove(source) && _requests.Count == 0)
                RefreshTrails();
        }

        private void RefreshTrails()
        {
            bool emit = _subscribed && _requests.Count > 0 && !_agent.IsDead;
            if (_trails == null)
            {
                if (!emit) return;
                // 한 번도 잔상을 요청하지 않은 적은 렌더러를 생성하지 않는다.
                _trails = new TrailRenderer[trailPoints.Length];
                for (int i = 0; i < trailPoints.Length; i++)
                    _trails[i] = Instantiate(trailPrefab, trailPoints[i], false);
            }

            foreach (TrailRenderer trail in _trails)
            {
                if (emit && !trail.emitting) trail.Clear();
                trail.emitting = emit;
            }
        }

        public void ClearTrails()
        {
            if (_trails == null) return;
            foreach (TrailRenderer trail in _trails)
                trail.Clear();
        }

        private void ResetTrails()
        {
            _requests.Clear();
            RefreshTrails();
            ClearTrails();
        }

        private void OnDisable()
        {
            if (!_subscribed) return;
            _subscribed = false;
            _agent.OnDeath.RemoveListener(ResetTrails);
            _agent.OnHit.RemoveListener(StopLimbTrails);
            _trigger.OnAnimationEnd -= StopLimbTrails;
            _skills.OnCurrentSkillEnd -= StopLimbTrails;
            ResetTrails();
        }
    }
}
