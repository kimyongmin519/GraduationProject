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
        private bool _wasWeaponOnBack;
        
        public PlayerClimbState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _climbModule = _player.GetModule<PlayerClimbModule>();
            _playerMover = _player.GetModule<PlayerMover>();
            _weaponSockets = _player.GetModule<PlayerWeaponSocketModule>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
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
            
            _climbModule.PlayClimbAnimation(!_climbModule.EnterFromTop, transitionDuration);
            
            _player.PlayerInput.OnMovementChange += _climbModule.SetClimbInput;
            _climbModule.SetClimbInput(_player.PlayerInput.Movement);
        }
        
        public override void Update()
        {
            if (!_climbModule.TryGetExitPoint(out Transform exitPoint))
                return;

            _player.GetModule<PlayerMover>().Teleport(exitPoint.position);
            _player.ChangeState(PlayerState.IDLE, 0.2f);
        }
        
        public override void Exit()
        {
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
