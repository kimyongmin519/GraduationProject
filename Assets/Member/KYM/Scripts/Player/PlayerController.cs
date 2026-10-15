using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.FSM;
using Member.KYM.Scripts.Player.FSM.Interface;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerController : Agent
    {
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        [SerializeField] private StateListSO playerStates;
        
        private StateMachine _stateMachine;
        public bool IsRunning => _stateMachine?.CurrentState is FSM.PlayerRunState;
        public bool IsHit => _stateMachine?.CurrentState is FSM.PlayerHitState;
        public bool IsLocomotionState => _stateMachine?.CurrentState is FSM.PlayerIdleState
            || _stateMachine?.CurrentState is FSM.PlayerWalkState;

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
                    ChangeState(FSM.PlayerState.RUN, 0.15f);
                return;
            }

            ChangeState(hasMovementInput ? FSM.PlayerState.WALK : FSM.PlayerState.IDLE, 0.15f);
        }

        protected override void HandleHitEvent()
        {
            ChangeState(FSM.PlayerState.HIT, 0.05f);
        }

        protected override void HandleDeath()
        {
            base.HandleDeath();
            ChangeState(FSM.PlayerState.DEATH, 0.1f);
        }

        private void Start()
        {
            ChangeState(FSM.PlayerState.IDLE, transitionDuration: 0); //즉시 IDLE로 변경한다.
        }
        
        

        private void Update()
        {
            _stateMachine.UpdateMachine();
        }
        
        public void ChangeState(FSM.PlayerState newState, float transitionDuration)
        {
            if (IsDead && newState != FSM.PlayerState.DEATH) return;
            _stateMachine.ChangeState((int)newState, transitionDuration);
        }
    }
}
