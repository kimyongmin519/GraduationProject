using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerFallState : AbstractPlayerState
    {
        private readonly PlayerSkillModule _skills;
        private readonly PlayerRenderer _playerRenderer;
        private readonly AgentLimbTrailModule _limbTrails;
        private bool _previousManualMove;
        private bool _previousRootMotion;
        private bool _previousAnimatorRotation;

        public PlayerFallState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _skills = agent.GetModule<PlayerSkillModule>();
            _playerRenderer = agent.GetModule<PlayerRenderer>();
            _limbTrails = agent.GetModule<AgentLimbTrailModule>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _skills.StopSkillIfNotFinished();
            _previousManualMove = _controlMovement.CanManualMove;
            _previousRootMotion = _playerRenderer.UseRootMotion;
            _previousAnimatorRotation = _playerRenderer.UpdateRotationByAnimator;
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            _playerRenderer.UseRootMotion = false;
            _playerRenderer.UpdateRotationByAnimator = false;
            _player.PlayerInput.SetInputRestriction(this, PlayerInputMask.None);
            _limbTrails.RequestLimbTrails(this);
            base.Enter(transitionDuration, layerIndex);
        }

        public override void Exit()
        {
            _limbTrails.ReleaseLimbTrails(this);
            _controlMovement.CanManualMove = _previousManualMove;
            _playerRenderer.UseRootMotion = _previousRootMotion;
            _playerRenderer.UpdateRotationByAnimator = _previousAnimatorRotation;
            _player.PlayerInput.ClearInputRestriction(this);
            base.Exit();
        }
    }
}
