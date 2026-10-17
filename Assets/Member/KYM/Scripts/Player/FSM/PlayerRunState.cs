using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerRunState : PlayerWalkState
    {
        public PlayerRunState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            
        }

        protected override void HandleMovementChange(Vector2 movementKey)
        {
            // 이동키를 놓으면 마지막 방향으로 계속 달리고, SPACE를 놓으면 종료한다.
            if (movementKey.sqrMagnitude >= INPUT_DEADZONE * INPUT_DEADZONE)
                _controlMovement.SetMovementDirection(movementKey);
        }
    }
}
