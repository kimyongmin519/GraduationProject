using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerClimbState : AbstractPlayerState
    {
        private PlayerClimbModule _climbModule;
        private bool _previousManualMove; //그전 이동 가능 여부를 저장하기 위함.
        private PlayerMover _playerMover;
        private readonly PlayerWeaponSocketModule _weaponSockets;
        private readonly AgentTrigger _trigger;
        private bool _wasWeaponOnBack;
        
        private bool _topExitAnimationEnded;
        
        public PlayerClimbState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _climbModule = _player.GetModule<PlayerClimbModule>();
            _playerMover = _player.GetModule<PlayerMover>();
            _weaponSockets = _player.GetModule<PlayerWeaponSocketModule>();
            _trigger = agent.GetModule<AgentTrigger>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _topExitAnimationEnded = false;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            _previousManualMove = _controlMovement.CanManualMove;
            if (_weaponSockets != null)
            {
                _wasWeaponOnBack = _weaponSockets.IsOnBack;
                _weaponSockets.ShowOnBack();
            }
            
            // 조작 이동 정지
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _controlMovement.RotateTo(-_climbModule.CurrentLadder.transform.forward);
            
            _playerMover.Teleport(_climbModule.EnterPoint.position);
            _climbModule.IgnoreClimberCollisions();
            
            _climbModule.PlayClimbAnimation(!_climbModule.EnterFromTop, transitionDuration);
            
            _player.PlayerInput.OnMovementChange += _climbModule.SetClimbInput;
            _climbModule.SetClimbInput(_player.PlayerInput.Movement);
        }
        

        public override void Update()
        {
            if (_climbModule.IsExitingAtTop)
            {
                if (_topExitAnimationEnded)
                    _player.ChangeState(PlayerState.IDLE, 0.2f);

                return;
            }

            if (!_climbModule.TryGetExitPoint(out Transform exitPoint))
                return;

            if (exitPoint == _climbModule.CurrentLadder.TopExitPoint)
            {
                _player.PlayerInput.OnMovementChange -= _climbModule.SetClimbInput;
                _climbModule.BeginTopExit();

                _renderer.PlayClip(_climbModule.ClimbExitUpHash,
                    crossFadeDuration: 0.2f, normalizedTime: 0f);
                return;
            }

            _playerMover.Teleport(exitPoint.position);
            _player.ChangeState(PlayerState.IDLE, 0.2f);
        }
        
        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (_climbModule.IsExitingAtTop
                && animationEvent.animatorStateInfo.shortNameHash == _climbModule.ClimbExitUpHash)
            {
                _topExitAnimationEnded = true;
            }
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _climbModule.EndTopExit();
            _player.PlayerInput.OnMovementChange -= _climbModule.SetClimbInput;
            if (_weaponSockets != null)
                _weaponSockets.SetOnBack(_wasWeaponOnBack);
            
            if (!_player.IsDead)
                _controlMovement.CanManualMove = _previousManualMove;

            _climbModule.ClearLadder();
            base.Exit();
        }
    }
}
