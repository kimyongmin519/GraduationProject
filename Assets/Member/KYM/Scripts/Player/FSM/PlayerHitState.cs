using Member.KYM.Scripts.Agents;

using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerHitState : AbstractPlayerState
    {
        private readonly PlayerSkillModule _skillModule;
        private readonly PlayerRenderer _playerRenderer;
        private readonly AgentTrigger _trigger;
        private bool _previousManualMove;
        private bool _previousAnimatorRotation;

        public PlayerHitState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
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
            base.Enter(transitionDuration, layerIndex);
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _controlMovement.CanManualMove = _previousManualMove;
            _playerRenderer.UpdateRotationByAnimator = _previousAnimatorRotation;
            base.Exit();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            _player.ChangeState(PlayerState.IDLE, 0.1f);
        }
    }
}
