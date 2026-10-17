using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerWakeUpState : AbstractPlayerState
    {
        private readonly AgentTrigger _trigger;

        public PlayerWakeUpState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _trigger = agent.GetModule<AgentTrigger>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _player.PlayerInput.SetPlayerControl(false, allowInteraction: false);
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            base.Enter(transitionDuration, layerIndex);
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            if (!_player.IsDead)
            {
                _controlMovement.CanManualMove = true;
                _player.PlayerInput.SetPlayerControl(true);
            }
            base.Exit();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            // 블렌딩 중 이전 상태에서 발생한 종료 이벤트는 받지 않는다.
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            if (state.shortNameHash != _stateClipHash && state.fullPathHash != _stateClipHash)
                return;

            _player.ChangeState(PlayerState.IDLE, 0.1f);
        }
    }
}
