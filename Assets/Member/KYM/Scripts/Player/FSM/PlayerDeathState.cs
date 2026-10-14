using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerDeathState : AbstractPlayerState
    {
        private readonly PlayerSkillModule _skillModule;
        private readonly PlayerRenderer _playerRenderer;

        public PlayerDeathState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _skillModule = agent.GetModule<PlayerSkillModule>();
            _playerRenderer = agent.GetModule<PlayerRenderer>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _skillModule.StopSkillIfNotFinished();

            Vector3 hitDir = _agent.ActionData.Attacker.transform.position - _player.transform.position;
            hitDir.y = 0;
            hitDir.Normalize();
            
            _controlMovement.RotateTo(hitDir);
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _controlMovement.CanManualMove = false;
            base.Enter(transitionDuration, layerIndex);
        }
    }
}
