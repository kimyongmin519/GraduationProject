using Member.KYM.Scripts.Agents;

using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerStunHitState : AbstractPlayerState
    {
        private readonly PlayerSkillModule _skillModule;
        private readonly PlayerRenderer _playerRenderer;
        private readonly AgentTrigger _trigger;
        private readonly PlayerMover _playerMover;
        private bool _previousManualMove;
        private bool _previousAnimatorRotation;
        private bool _previousVerticalRootMotion;
        private bool _previousUseRootMotion;
        private int _hitClipHash;

        public PlayerStunHitState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _skillModule = agent.GetModule<PlayerSkillModule>();
            _playerRenderer = agent.GetModule<PlayerRenderer>();
            _trigger = agent.GetModule<AgentTrigger>();
            _playerMover = agent.GetModule<PlayerMover>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _skillModule.StopSkillIfNotFinished();

            _previousVerticalRootMotion = _playerMover.UseVerticalRootMotion;
            _previousUseRootMotion = _playerRenderer.UseRootMotion;

            bool isLaunch = _player.ActionData.HitReaction == HitReactionType.Launch;
            _playerMover.SetVerticalRootMotion(isLaunch);

            if (isLaunch)
                _playerRenderer.UseRootMotion = true;

            _previousManualMove = _controlMovement.CanManualMove;
            _previousAnimatorRotation = _playerRenderer.UpdateRotationByAnimator;
            _controlMovement.CanManualMove = false;
            _playerRenderer.UpdateRotationByAnimator = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);

            // 공격자 정보가 없는 피해는 정면 피격으로 표시한다.
            Vector3 direction = _player.ActionData.Attacker != null
                ? _player.ActionData.Attacker.transform.position - _player.transform.position
                : _player.transform.forward;
            _playerRenderer.SetHitDirection(direction);
            _playerRenderer.RandomizeHitVariant();
            
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;

            _hitClipHash = _playerRenderer.GetHitClipHash(_player.ActionData.HitReaction);

            _playerRenderer.PlayClip(
                _hitClipHash,
                crossFadeDuration: transitionDuration,
                normalizedTime: 0f,
                layerIndex: layerIndex);
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _playerMover.SetVerticalRootMotion(_previousVerticalRootMotion);
            _playerRenderer.UseRootMotion = _previousUseRootMotion;
            _controlMovement.CanManualMove = _previousManualMove;
            _playerRenderer.UpdateRotationByAnimator = _previousAnimatorRotation;
            base.Exit();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (animationEvent == null) return;

            Animator animator = _playerRenderer.Animator;
            int layer = _playerRenderer.WeaponLayerIndex;

            if (animator.IsInTransition(layer)) return;

            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(layer);

            if (currentState.shortNameHash != _hitClipHash) return;

            if (animationEvent.animatorStateInfo.fullPathHash != currentState.fullPathHash)
                return;

            _player.ChangeState(PlayerState.IDLE, 0.1f);
        }
    }
}
