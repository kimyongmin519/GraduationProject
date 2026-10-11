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
            _controlMovement.SetMovementDirection(movementKey);
            // 이동키를 놓아도 RUN을 유지한다. 종료는 달리기 입력 해제 이벤트가 처리한다.
        }
    }
}
