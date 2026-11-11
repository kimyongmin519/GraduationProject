using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerClimbModule : MonoBehaviour, IModule
    {
        [SerializeField] private AnimParamSO climbUpParam;
        [SerializeField] private AnimParamSO climbDownParam;
        [SerializeField] private AnimParamSO climbSpeedParam;

        private bool _climbUp; //사다리 타기 방향
        private float _climbInput;
        
        private PlayerController _player;
        public Ladder CurrentLadder { get; private set; }
        
        public bool EnterFromTop { get; private set; } //위에서 내려가기 시작했는지
        public Transform EnterPoint => EnterFromTop
            ? CurrentLadder.TopEnterPoint : CurrentLadder.BottomEnterPoint;

        private IRenderer _renderer;
        
        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            Debug.Assert(_player != null, "플레이어 Climb모듈은 오너가 플레이어여야합니다!");
            _renderer = owner.GetModule<IRenderer>();
        }
        
        public void BeginClimb(Ladder ladder, bool enterFromTop)
        {
            if (!_player.IsLocomotionState || _player.GetModule<PlayerControlModule>().IsLocked)
                return;
            
            SetLadder(ladder, enterFromTop);

            _player.ChangeState(PlayerState.CLIMB, 0.15f);
        }

        private void SetLadder(Ladder ladder, bool enterFromTop)
        {
            CurrentLadder = ladder;
            EnterFromTop = enterFromTop;
        }

        public void PlayClimbAnimation(bool climbUp, float transitionTime = 0.2f)
        {
            _climbUp = climbUp;

            AnimParamSO targetParam = climbUp ? climbUpParam : climbDownParam;
            _renderer.PlayClip(targetParam.ParamHash,
                crossFadeDuration: transitionTime, normalizedTime: 0f);
        }
        
        public void SetClimbInput(Vector2 input)
        {
            _climbInput = Mathf.Abs(input.y) > 0.1f ? input.y : 0f;

            if (!Mathf.Approximately(_climbInput,0f))
            {
                bool climbUp = _climbInput > 0f;
                
                if (climbUp != _climbUp)
                    PlayClimbAnimation(climbUp);
            }

            // 입력이 없으면 0, 키보드로 위·아래를 누르면 1.
            _renderer.Animator.SetFloat(climbSpeedParam.ParamHash, Mathf.Abs(_climbInput));
        }

        public void ClearLadder()
        {
            _climbInput = 0f;
            CurrentLadder = null;
        }

        public Vector3 CalculateRootMotionDelta(Vector3 deltaPosition)
        {
            if (Mathf.Approximately(_climbInput, 0f))
                return Vector3.zero;

            Vector3 axis = CurrentLadder.ClimbDirection;
            float distance = Vector3.Dot(_player.transform.position - CurrentLadder.BottomPoint.position, axis);
            float movement = Vector3.Dot(deltaPosition, axis);
            float remainingUp = Mathf.Max(0f, CurrentLadder.ClimbLength - distance);
            float remainingDown = Mathf.Max(0f, distance);

            return axis * Mathf.Clamp(movement, -remainingDown, remainingUp);
        }

        public bool TryGetExitPoint(out Transform exitPoint)
        {
            exitPoint = null;
            if (_climbInput == 0f) return false;

            bool movingUp = _climbInput > 0f;
            Transform destination = movingUp ? CurrentLadder.TopPoint : CurrentLadder.BottomPoint;
            float distance = Vector3.Distance(_player.transform.position, destination.position);
            float exitDistance = movingUp ? CurrentLadder.TopExitDistance : CurrentLadder.BottomExitDistance;
            if (distance > exitDistance) return false;

            exitPoint = movingUp ? CurrentLadder.TopExitPoint : CurrentLadder.BottomExitPoint;
            
            return exitPoint != null;
        }
    }
}
