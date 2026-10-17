using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerDownState : AbstractPlayerState
    {
        public PlayerDownState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _player.PlayerInput.SetPlayerControl(false, allowInteraction: false);
            base.Enter(transitionDuration, layerIndex);
        }

        public override void Exit()
        {
            if (!_player.IsDead)
            {
                _controlMovement.CanManualMove = true;
                _player.PlayerInput.SetPlayerControl(true);
            }
            base.Exit();
        }
    }
}
