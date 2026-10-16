using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.FSM;
using Member.KYM.Scripts.Player.FSM;
using Member.KYM.Scripts.Player.FSM.Interface;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerController : Agent
    {
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        [SerializeField] private StateListSO playerStates;
        
        private StateMachine _stateMachine;
        public bool IsRunning => _stateMachine?.CurrentState is PlayerRunState;
        public bool IsHit => _stateMachine?.CurrentState is PlayerHitState;
        public bool IsLocomotionState => _stateMachine?.CurrentState is PlayerIdleState
            || _stateMachine?.CurrentState is PlayerWalkState;

        protected override void InitializeModules()
        {
            base.InitializeModules();
            _stateMachine = new StateMachine(this, playerStates.states);
        }

        protected override void AfterInitializeModules()
        {
            base.AfterInitializeModules();
            PlayerInput.OnSprintKeyPressed += HandleSprintKeyPressed;
        }

        protected override void OnDestroy()
        {
            if (PlayerInput != null)
                PlayerInput.OnSprintKeyPressed -= HandleSprintKeyPressed;
            base.OnDestroy();
        }

        private void HandleSprintKeyPressed(bool isPressed)
        {
            if (_stateMachine.CurrentState is not ICanSprintState) return;

            bool hasMovementInput = PlayerInput.Movement.sqrMagnitude > 0.01f;
            if (isPressed)
            {
                if (hasMovementInput)
                    ChangeState(PlayerState.RUN, 0.3f);
                return;
            }

            ChangeState(hasMovementInput ? PlayerState.WALK : PlayerState.IDLE, 0.15f);
        }

        protected override void HandleHitEvent()
        {
            ChangeState(PlayerState.HIT, 0.05f);
        }

        protected override void HandleDeath()
        {
            base.HandleDeath();
            ChangeState(PlayerState.DEATH, 0.1f);
        }

        private void Start()
        {
            ChangeState(PlayerState.IDLE, transitionDuration: 0); //즉시 IDLE로 변경한다.
        }
        
        

        private void Update()
        {
            _stateMachine.UpdateMachine();
        }
        
        public void ChangeState(PlayerState newState, float transitionDuration)
        {
            if (IsDead && newState != PlayerState.DEATH) return;
            _stateMachine.ChangeState((int)newState, transitionDuration);
        }
    }
}
