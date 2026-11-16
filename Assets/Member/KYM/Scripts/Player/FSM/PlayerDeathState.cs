using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerDeathState : AbstractPlayerState
    {
        private readonly PlayerSkillModule _skillModule;
        private readonly PlayerRenderer _playerRenderer;
        private readonly AgentTrigger _trigger;
        private readonly PlayerRespawnModule _respawnModule;

        public PlayerDeathState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _skillModule = agent.GetModule<PlayerSkillModule>();
            _playerRenderer = agent.GetModule<PlayerRenderer>();
            _trigger = agent.GetModule<AgentTrigger>();
            _respawnModule = agent.GetModule<PlayerRespawnModule>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _skillModule.StopSkillIfNotFinished();

            if (_agent.ActionData?.Attacker != null)
            {
                Vector3 hitDir = _agent.ActionData.Attacker.transform.position - _player.transform.position;
                hitDir.y = 0f;
                _controlMovement.RotateTo(hitDir.normalized);
            }

            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _controlMovement.CanManualMove = false;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            base.Enter(transitionDuration, layerIndex);
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            base.Exit();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorStateInfo.shortNameHash != _stateClipHash)
                return;

            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _respawnModule.NotifyDeathAnimationEnded();
        }
    }
}
