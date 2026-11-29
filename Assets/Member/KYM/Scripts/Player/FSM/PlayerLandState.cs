using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerLandState : AbstractPlayerState
    {
        private readonly PlayerFallModule _fall;
        private readonly AgentTrigger _trigger;
        private readonly PlayerSkillModule _skills;
        private readonly PlayerRenderer _playerRenderer;
        private bool _previousManualMove;
        private bool _previousRootMotion;
        private bool _previousAnimatorRotation;

        public PlayerLandState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _fall = agent.GetModule<PlayerFallModule>();
            _trigger = agent.GetModule<AgentTrigger>();
            _skills = agent.GetModule<PlayerSkillModule>();
            _playerRenderer = agent.GetModule<PlayerRenderer>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _skills.StopSkillIfNotFinished();
            _previousManualMove = _controlMovement.CanManualMove;
            _previousRootMotion = _playerRenderer.UseRootMotion;
            _previousAnimatorRotation = _playerRenderer.UpdateRotationByAnimator;
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _playerRenderer.UseRootMotion = false;
            _playerRenderer.UpdateRotationByAnimator = false;
            _player.PlayerInput.SetInputRestriction(this, PlayerInputMask.None);
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            base.Enter(transitionDuration, layerIndex);
            _fall.ApplyLandingDamage();
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _controlMovement.CanManualMove = _previousManualMove;
            _playerRenderer.UseRootMotion = _previousRootMotion;
            _playerRenderer.UpdateRotationByAnimator = _previousAnimatorRotation;
            _player.PlayerInput.ClearInputRestriction(this);
            base.Exit();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (animationEvent == null) return;
            Animator animator = _playerRenderer.Animator;
            int layer = _playerRenderer.WeaponLayerIndex;
            if (animator.IsInTransition(layer)) return;
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(layer);
            if (state.shortNameHash != _stateClipHash
                || animationEvent.animatorStateInfo.fullPathHash != state.fullPathHash) return;

            _player.ChangeState(PlayerState.IDLE, 0.2f);
        }
    }
}
