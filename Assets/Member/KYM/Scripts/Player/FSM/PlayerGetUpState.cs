using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerGetUpState : AbstractPlayerState
    {
        private readonly PlayerSkillModule _skillModule;
        private readonly PlayerRenderer _playerRenderer;
        private readonly AgentTrigger _trigger;

        private bool _previousManualMove;
        private bool _previousAnimatorRotation;
        private bool _previousUseRootMotion;

        public PlayerGetUpState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _skillModule = agent.GetModule<PlayerSkillModule>();
            _playerRenderer = agent.GetModule<PlayerRenderer>();
            _trigger = agent.GetModule<AgentTrigger>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _skillModule.StopSkillIfNotFinished();

            _previousManualMove = _controlMovement.CanManualMove;
            _previousAnimatorRotation = _playerRenderer.UpdateRotationByAnimator;
            _previousUseRootMotion = _playerRenderer.UseRootMotion;

            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _playerRenderer.UpdateRotationByAnimator = false;
            _playerRenderer.UseRootMotion = true;

            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            base.Enter(transitionDuration, layerIndex);
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _controlMovement.CanManualMove = _previousManualMove;
            _playerRenderer.UpdateRotationByAnimator = _previousAnimatorRotation;
            _playerRenderer.UseRootMotion = _previousUseRootMotion;
            base.Exit();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (animationEvent == null) return;

            Animator animator = _playerRenderer.Animator;
            int layer = _playerRenderer.WeaponLayerIndex;
            if (animator.IsInTransition(layer)) return;

            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(layer);
            if (currentState.shortNameHash != _stateClipHash) return;
            if (animationEvent.animatorStateInfo.fullPathHash != currentState.fullPathHash) return;

            _player.ChangeState(PlayerState.IDLE, 0.15f);
        }
    }
}
