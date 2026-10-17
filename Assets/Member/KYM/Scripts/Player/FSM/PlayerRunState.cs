using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerRunState : PlayerWalkState
    {
        private readonly float _staminaCostPerSecond = 10f;

        public PlayerRunState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            
        }

        public override void Update()
        {
            base.Update();

            StaminaModule stamina = _player.StaminaModule;
            float cost = _staminaCostPerSecond * Time.deltaTime;
            stamina.TryUseStamina(Mathf.Min(cost, stamina.CurrentStamina));
            if (stamina.CurrentStamina > 0f) return;

            bool hasMovementInput = _player.PlayerInput.Movement.sqrMagnitude
                >= INPUT_DEADZONE * INPUT_DEADZONE;
            _player.ChangeState(hasMovementInput ? PlayerState.WALK : PlayerState.IDLE, 0.15f);
        }

        protected override void HandleMovementChange(Vector2 movementKey)
        {
            // 이동키를 놓으면 마지막 방향으로 계속 달리고, SPACE를 놓으면 종료한다.
            if (movementKey.sqrMagnitude >= INPUT_DEADZONE * INPUT_DEADZONE)
                _controlMovement.SetMovementDirection(movementKey);
        }
    }
}
