using System;
using Member.KYM.Scripts.Agents;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies.Boss
{
    // BT 액션은 애니메이션을 실행하고 모듈은 페이즈 규칙을 관리한다.
    public sealed class BossPhaseTransitionPlayback : IDisposable
    {
        private readonly AbstractEnemy _owner;
        private readonly BossPhaseModule _phaseModule;
        private readonly BossPhaseDataSO _data;
        private AgentTrigger _trigger;
        private Animator _animator;
        private NavAgentRenderer _navRenderer;
        private Behaviour _movement;
        
        //아래 3개 _resume필드는 페이즈 전환 후 그전 페이즈 애니메이션, 이동 설정을 보존하기 위함
        private bool _resumeNavigationPause;
        private bool _resumeMovement;
        private bool _resumeStopped;
        public bool Finished { get; private set; }

        public BossPhaseTransitionPlayback(AbstractEnemy owner, BossPhaseModule phaseModule)
        {
            _owner = owner;
            _phaseModule = phaseModule;
            _data = phaseModule.TransitionPhase;
        }

        public bool Start()
        {
            if (_data == null || _data.TransitionAnimation == null) return false;
            _trigger = _owner.Trigger;
            _animator = _owner.Renderer?.Animator;
            if (_animator == null || _trigger == null)
            {
                Debug.LogError("보스가 페이즈 전환을 할려면 Animator와 AgentTrigger가 있어야합니다!", _owner);
            }
            
            _navRenderer = _owner.Renderer as NavAgentRenderer;
            _movement = _owner.NavMovement as Behaviour; //인터페이스여서
            Debug.Assert(_navRenderer != null && _movement != null);
            _resumeNavigationPause = _navRenderer != null && _navRenderer.NavigationAnimationPaused;
            _resumeMovement = _movement != null && _movement.enabled;
            _phaseModule.OnTransitionEnded += Dispose;
            try
            {
                _owner.NavMovement?.CancelTurn();
                _movement.enabled = false;
                _navRenderer.NavigationAnimationPaused = true;
                NavMeshAgent nav = _owner.NavMovement?.NavAgent;
                
                _resumeStopped = nav.isStopped;
                nav.isStopped = true;
                nav.velocity = Vector3.zero;
                // 렌더러를 활성화한 상태로 유지해 전환 애니메이션의 루트 모션을 적용한다.
                _trigger.OnAnimationEndDetailed += HandlePhaseAnimationEnd;
                _owner.Renderer.PlayClip(_data.TransitionAnimation.ParamHash, crossFadeDuration: _data.TransitionCrossFade, normalizedTime: 0f);
                _phaseModule.NotifyTransitionAnimationStarted();
                return true;
            }
            catch (Exception exception)
            {
                Dispose();
                Debug.LogException(exception, _owner);
                return false;
            }
        }

        private void HandlePhaseAnimationEnd(AnimationEvent animationEvent)
        {
            if (animationEvent == null) return; //애니메이션 이벤트가 없는데 호출되었으면 겟아웃
            int expected = _data.TransitionAnimation.ParamHash;
            AnimatorStateInfo state = animationEvent.animatorStateInfo; //이벤트를 발생시긴 애니메이션의 상태 정보
            bool fromLayerZero = _animator != null
                && (state.fullPathHash == _animator.GetCurrentAnimatorStateInfo(0).fullPathHash
                    || (_animator.IsInTransition(0)
                        && state.fullPathHash == _animator.GetNextAnimatorStateInfo(0).fullPathHash));
            if (fromLayerZero && (state.shortNameHash == expected || state.fullPathHash == expected))
                Finished = true;
        }

        public void Dispose()
        {
            _phaseModule.OnTransitionEnded -= Dispose;
            if (_trigger != null) _trigger.OnAnimationEndDetailed -= HandlePhaseAnimationEnd;
            if (_navRenderer != null) _navRenderer.NavigationAnimationPaused = _resumeNavigationPause;
            if (_movement != null) _movement.enabled = _resumeMovement;
            var nav = _owner != null ? _owner.NavMovement?.NavAgent : null;
            if (nav != null && nav.isActiveAndEnabled && nav.isOnNavMesh)
                nav.isStopped = _owner.IsDead || _owner.Health.CurrentHealth <= 0f || _resumeStopped;
        }
    }
}
