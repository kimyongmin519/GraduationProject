using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Player.Combat;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerRestState : AbstractPlayerState
    {
        private enum RestPhase { SittingDown, Seated, StandingUp, Finished }

        private readonly PlayerInteractionModule _interaction;
        private readonly PlayerMover _mover;
        private readonly AgentTrigger _trigger;
        private readonly PlayerWeaponSocketModule _weaponSockets;

        private Bonfire _bonfire;
        private RestPhase _phase;
        private bool _previousManualMove;
        private bool _wasWeaponOnBack;

        public bool CanStand => _phase == RestPhase.Seated;

        public PlayerRestState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _interaction = agent.GetModule<PlayerInteractionModule>();
            _mover = agent.GetModule<PlayerMover>();
            _trigger = agent.GetModule<AgentTrigger>();
            _weaponSockets = agent.GetModule<PlayerWeaponSocketModule>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _bonfire = (Bonfire)_interaction.Target;
            bool isRespawnStand = _interaction.IsRespawnStand;
            if (!isRespawnStand)
                _interaction.SaveCheckpoint(_bonfire);
            _phase = RestPhase.SittingDown;
            _previousManualMove = _controlMovement.CanManualMove;
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);

            if (!isRespawnStand)
            {
                Pose pose = _bonfire.GetInteractionPose(_player.transform.position);
                _mover.Teleport(pose.position, pose.rotation);
            }
            _wasWeaponOnBack = _weaponSockets.IsOnBack;
            _weaponSockets.ShowOnBack();

            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            if (isRespawnStand)
            {
                _phase = RestPhase.Seated;
                TryStand();
                return;
            }

            _renderer.PlayClip(_bonfire.SitAnimParam.ParamHash, transitionDuration, 0f, layerIndex);
        }

        public bool TryStand()
        {
            if (!CanStand) return false;

            _phase = RestPhase.StandingUp;
            _interaction.RefreshInteractionState();
            _renderer.PlayClip(_bonfire.StandAnimParam.ParamHash, 0.2f, 0f);
            return true;
        }

        public override void Update()
        {
            if (_phase == RestPhase.Finished)
                _player.ChangeState(PlayerState.IDLE, 0.25f);
        }

        private void HandleAnimationEnd(AnimationEvent evt)
        {
            int stateHash = evt.animatorStateInfo.shortNameHash;
            if (_phase == RestPhase.SittingDown && stateHash == _bonfire.SitAnimParam.ParamHash)
            {
                _phase = RestPhase.Seated;
                _interaction.RefreshInteractionState();
                _bonfire.CompleteRest();
            }
            else if (_phase == RestPhase.StandingUp && stateHash == _bonfire.StandAnimParam.ParamHash)
            {
                _phase = RestPhase.Finished;
            }
        }

        public override void Exit()
        {
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _controlMovement.CanManualMove = _previousManualMove;
            _weaponSockets.SetOnBack(_wasWeaponOnBack);
            _interaction.ClearInteraction();
            _bonfire = null;
        }
    }
}
