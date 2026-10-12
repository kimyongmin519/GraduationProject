using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Player.FSM.Interface;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerWalkState : AbstractPlayerState, ICanSprintState
    {
        public PlayerWalkState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _player.PlayerInput.OnMovementChange += HandleMovementChange;
            HandleMovementChange(_player.PlayerInput.Movement);
        }

        public override void Exit()
        {
            _player.PlayerInput.OnMovementChange -= HandleMovementChange;
            base.Exit();
        }

        protected virtual void HandleMovementChange(Vector2 movementKey)
        {
            _controlMovement.SetMovementDirection(movementKey);
            
            if (movementKey.magnitude < INPUT_DEADZONE)
            {
                _player.ChangeState(PlayerState.IDLE, transitionDuration: 0.1f); //IDLE상태로 전환한다.
                return;
            }
        }
    }
}
