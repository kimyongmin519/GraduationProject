using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerIdleState : AbstractPlayerState
    {
        public PlayerIdleState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _player.PlayerInput.OnMovementChange += HandleMovementChange;
            _controlMovement.SetMovementDirection(Vector2.zero);
            
            HandleMovementChange(_player.PlayerInput.Movement);
        }

        public override void Exit()
        {
            _player.PlayerInput.OnMovementChange -= HandleMovementChange;
            base.Exit();
        }

        private void HandleMovementChange(Vector2 movementKey)
        {
            if (movementKey.magnitude > INPUT_DEADZONE)
            {
                PlayerState nextState = _player.PlayerInput.IsSprintPressed
                    ? PlayerState.RUN : PlayerState.WALK;
                _player.ChangeState(nextState, transitionDuration: 0.15f);
                _controlMovement.SetMovementDirection(movementKey);
            }
        }
    }
}
