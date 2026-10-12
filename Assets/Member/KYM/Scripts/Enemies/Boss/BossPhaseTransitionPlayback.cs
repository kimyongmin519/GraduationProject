using System;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss
{
    // BT 액션은 애니메이션을 실행하고 모듈은 페이즈 규칙을 관리한다.
    public sealed class BossPhaseTransitionPlayback : IDisposable
    {
        private readonly AbstractEnemy _owner;
        private readonly BossPhaseModule _phases;
        private readonly BossPhaseDataSO _data;
        private AgentTrigger _trigger;
        private Animator _animator;
        private NavAgentRenderer _navRenderer;
        private Behaviour _movement;
        private bool _resumeNavigationPause;
        private bool _resumeMovement;
        private bool _resumeStopped;
        private bool _hasNavSnapshot;
        private bool _started;

        public bool Finished { get; private set; }

        public BossPhaseTransitionPlayback(AbstractEnemy owner, BossPhaseModule phases)
        {
            _owner = owner;
            _phases = phases;
            _data = phases.TransitionPhase;
        }

        public bool Start()
        {
            if (_started || _data == null || _data.TransitionAnimation == null) return false;
            _trigger = _owner.Trigger;
            _animator = _owner.AgentRenderer?.Animator;
            if (_trigger == null || _animator == null || !_animator.isActiveAndEnabled
                || !_animator.HasState(0, _data.TransitionAnimation.ParamHash)
                || float.IsNaN(_data.TransitionCrossFade) || float.IsInfinity(_data.TransitionCrossFade))
            {
                Debug.LogError("페이즈 전환에는 AgentTrigger와 활성 Animator의 유효한 레이어 0 애니메이션 상태 및 블렌딩 시간이 필요합니다.", _owner);
                return false;
            }
            _navRenderer = _owner.AgentRenderer as NavAgentRenderer;
            _movement = _owner.NavMovement as Behaviour;
            _resumeNavigationPause = _navRenderer != null && _navRenderer.NavigationAnimationPaused;
            _resumeMovement = _movement != null && _movement.enabled;
            _started = true;
            _phases.OnTransitionEnded += Dispose;
            try
            {
                _owner.NavMovement?.CancelTurn();
                if (_movement != null) _movement.enabled = false;
                if (_navRenderer != null) _navRenderer.NavigationAnimationPaused = true;
                var nav = _owner.NavMovement?.NavAgent;
                _hasNavSnapshot = nav != null && nav.isActiveAndEnabled && nav.isOnNavMesh;
                if (_hasNavSnapshot)
                {
                    _resumeStopped = nav.isStopped;
                    nav.isStopped = true;
                    nav.velocity = Vector3.zero;
                }
                // 렌더러를 활성화한 상태로 유지해 전환 애니메이션의 루트 모션을 적용한다.
                _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
                _owner.AgentRenderer.PlayClip(_data.TransitionAnimation.ParamHash, 0f,
                    Mathf.Max(0f, _data.TransitionCrossFade));
                return true;
            }
            catch (Exception exception)
            {
                Dispose();
                Debug.LogException(exception, _owner);
                return false;
            }
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (!_started || animationEvent == null || !animationEvent.isFiredByAnimator) return;
            int expected = _data.TransitionAnimation.ParamHash;
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            bool fromLayerZero = _animator != null
                && (state.fullPathHash == _animator.GetCurrentAnimatorStateInfo(0).fullPathHash
                    || (_animator.IsInTransition(0)
                        && state.fullPathHash == _animator.GetNextAnimatorStateInfo(0).fullPathHash));
            if (fromLayerZero && (state.shortNameHash == expected || state.fullPathHash == expected))
                Finished = true;
        }

        public void Dispose()
        {
            if (!_started) return;
            _started = false;
            _phases.OnTransitionEnded -= Dispose;
            if (_trigger != null) _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            if (_navRenderer != null) _navRenderer.NavigationAnimationPaused = _resumeNavigationPause;
            if (_movement != null) _movement.enabled = _resumeMovement;
            var nav = _owner != null ? _owner.NavMovement?.NavAgent : null;
            if (_hasNavSnapshot && nav != null && nav.isActiveAndEnabled && nav.isOnNavMesh)
                nav.isStopped = _owner.IsDead || _owner.Health.CurrentHealth <= 0f || _resumeStopped;
            _hasNavSnapshot = false;
        }
    }
}
