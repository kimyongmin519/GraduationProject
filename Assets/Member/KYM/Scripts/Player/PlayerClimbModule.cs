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
        [Header("빠른 하강")]
        [SerializeField, Min(0.1f)] private float fastDescendSpeed = 5f;

        public bool IsExitingAtTop { get; private set; }
        public bool IsFastDescending { get; private set; }
        public float FastDescendSpeed => fastDescendSpeed;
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
            EndFastDescent();
            IsExitingAtTop = true;
            SetClimbMotion(0f);
        }

        public void EndTopExit()
        {
            IsExitingAtTop = false;
        }

        public void SetClimbInput(Vector2 input)
        {
            if (IsFastDescending || IsExitingAtTop) return;
            float motion = Mathf.Abs(input.y) > 0.1f ? input.y : 0f;
            SetClimbMotion(motion);
        }

        public void BeginFastDescent()
        {
            if (IsFastDescending || IsExitingAtTop || CurrentLadder == null) return;
            IsFastDescending = true;
            SetClimbMotion(-1f);
        }

        public void EndFastDescent()
        {
            if (!IsFastDescending) return;
            IsFastDescending = false;
            SetClimbMotion(0f);
        }

        protected override void OnDisable()
        {
            IsFastDescending = false;
            base.OnDisable();
        }
    }
}
