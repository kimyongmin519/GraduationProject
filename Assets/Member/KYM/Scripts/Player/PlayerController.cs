using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.FSM;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Player.FSM;
using Member.KYM.Scripts.Player.FSM.Interface;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerController : Agent
    {
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        [SerializeField] private StateListSO playerStates;
        [SerializeField] private PlayerState initialState = PlayerState.IDLE;
        
        [Header("사운드 관련")]
        [SerializeField] private SoundClipSO hurtSound;
        [SerializeField] private GameEventChannelSO soundChannel;
        
        private StateMachine _stateMachine;
        private PlayerControlModule _controlModule;
        private PlayerFallModule _fallModule;
        public bool IsFalling => _stateMachine?.CurrentState is PlayerFallState;
        public bool IsLanding => _stateMachine?.CurrentState is PlayerLandState;
        protected override bool CanReactToHit => _fallModule == null || !_fallModule.IsApplyingLandingDamage;
        public bool IsRunning => _stateMachine?.CurrentState is PlayerRunState;
        public bool IsHit => _stateMachine?.CurrentState is PlayerStunHitState;
        public bool IsKnockedDown => _stateMachine?.CurrentState is PlayerKnockdownState;
        public bool IsGettingUp => _stateMachine?.CurrentState is PlayerGetUpState;
        public bool IsResting => _stateMachine?.CurrentState is PlayerRestState;
        public bool CanStandFromRest => _stateMachine?.CurrentState is PlayerRestState { CanStand: true };

        public bool TryStandFromRest() => _stateMachine?.CurrentState is PlayerRestState rest && rest.TryStand();
        public bool IsLocomotionState => _stateMachine?.CurrentState is PlayerIdleState
            || _stateMachine?.CurrentState is PlayerWalkState; //정상 조작 이동하는 상태인가?
        public bool IsClimbing =>
            _stateMachine?.CurrentState is PlayerClimbState;
        public StaminaModule StaminaModule { get; private set; }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            _controlModule = GetModule<PlayerControlModule>();
            _fallModule = GetModule<PlayerFallModule>();
            _stateMachine = new StateMachine(this, playerStates.states);
            StaminaModule = GetModule<StaminaModule>();
        }

        protected override void AfterInitializeModules()
        {
            base.AfterInitializeModules();
            PlayerInput.OnSprintKeyPressed += HandleSprintKeyPressed;
        }

        protected override void OnDestroy()
        {
            _stateMachine?.CurrentState?.Exit();

            if (PlayerInput != null)
                PlayerInput.OnSprintKeyPressed -= HandleSprintKeyPressed;
            base.OnDestroy();
        }

        private void HandleSprintKeyPressed(bool isPressed)
        {
            if (_controlModule.IsLocked) return;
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
            if (_controlModule.IsLocked) return;
            PlayerState state = ActionData.HitReaction == HitReactionType.HeavyHit
                ? PlayerState.KNOCKDOWN : PlayerState.STUN_HIT;
            
                        
            if (hurtSound != null && soundChannel != null)
                soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(
                   transform.position, hurtSound, 0, transform));
            
            ChangeState(state, 0.01f);
        }

        protected override void HandleDeath()
        {
            base.HandleDeath();
            ChangeState(PlayerState.DEATH, 0.1f);
        }

        public void KillFromEnvironment()
        {
            if (IsDead) return;

            if (ActionData != null)
                ActionData.Attacker = null;

            Health.Kill();
        }

        private void Start()
        {
            if (!_controlModule.IsLocked)
                PlayerInput.SetPlayerControl(true);
            PlayerInput.EnableMenuInput();
            ChangeState(initialState, transitionDuration: 0);
        }

        private void Update()
        {
            if (!_controlModule.IsLocked) _stateMachine.UpdateMachine();
        }
        
        public void ChangeState(PlayerState newState, float transitionDuration)
        {
            if (IsDead && newState != PlayerState.DEATH) return;
            _stateMachine.ChangeState((int)newState, transitionDuration);
        }
    }
}
