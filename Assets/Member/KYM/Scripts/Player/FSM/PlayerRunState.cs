using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerRunState : PlayerWalkState
    {
        private readonly float _staminaCostPerSecond = 5f;
        private StaminaModule _staminaModule;

        public PlayerRunState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            
            _staminaModule = _agent.GetModule<StaminaModule>();
        }

        public override void Update()
        {
            base.Update();
            
            float cost = _staminaCostPerSecond * Time.deltaTime;
            _staminaModule.TryUseStamina(Mathf.Min(cost, _staminaModule.CurrentStamina));
            if (_staminaModule.CurrentStamina > 0f) return;
            
            bool hasMovementInput = (_player.PlayerInput.Movement.sqrMagnitude >= INPUT_DEADZONE * INPUT_DEADZONE)
                                    && !_player.PlayerInput.IsSprintPressed;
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
