using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerClimbModule : AgentClimbModule
    {
        [SerializeField] private AnimParamSO climbExitUpParam;

        public bool IsExitingAtTop { get; private set; }
        public int ClimbExitUpHash => climbExitUpParam!.ParamHash;

        private PlayerController _player;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _player = owner as PlayerController;
            Debug.Assert(_player != null, "PlayerClimbModule의 오너는 플레이어여야 합니다.");
        }

        public void BeginClimb(Ladder ladder, bool enterFromTop)
        {
            if (!_player.IsLocomotionState || _player.GetModule<PlayerControlModule>().IsLocked)
                return;

            SetLadder(ladder, enterFromTop);
            _player.ChangeState(PlayerState.CLIMB, 0.15f);
        }
        
        public void BeginTopExit()
        {
            IsExitingAtTop = true;
            SetClimbMotion(0f);
        }

        public void EndTopExit()
        {
            IsExitingAtTop = false;
        }

        public void SetClimbInput(Vector2 input)
        {
            float motion = Mathf.Abs(input.y) > 0.1f ? input.y : 0f;
            SetClimbMotion(motion);
        }
    }
}
