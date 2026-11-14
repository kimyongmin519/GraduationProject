using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Player.Combat;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;
using Pose = Member.KYM.Scripts.Player.Interaction.Pose;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerInteractState : AbstractPlayerState
    {
        private PlayerInteractionModule _interactionModule;
        private PlayerMover _playerMover;
        private PlayerAnimateTrigger _playerTrigger;
        private PlayerWeaponSocketModule _weaponSocketModule;

        private bool _previousManualMove;
        private int _interactionClipHash;
        private bool _animationEnd;
        
        public PlayerInteractState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _interactionModule = agent.GetModule<PlayerInteractionModule>();
            _playerMover = agent.GetModule<PlayerMover>();
            _playerTrigger = agent.GetModule<PlayerAnimateTrigger>();
            _weaponSocketModule = agent.GetModule<PlayerWeaponSocketModule>();
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            IAnimatedInteractable target = _interactionModule.Target;
            Transform point = target.InteractionPoint;
            _interactionClipHash = target.InteractAnimParam.ParamHash;

            _previousManualMove = _controlMovement.CanManualMove;
            _controlMovement.CanManualMove = false;
            _controlMovement.SetMovementDirection(Vector2.zero);
            _controlMovement.SetMovementVelocity(Vector3.zero);
            
            Pose pose = target.GetInteractionPose(_player.transform.position);
            _playerMover.Teleport(pose.Position, pose.Rotation);

            _playerTrigger.OnInteractionContact += HandleContact;
            _playerTrigger.OnAnimationEndDetailed += HandleAnimationEnd;

            _weaponSocketModule.ShowOnBack();

            _animationEnd = false;
            _renderer.PlayClip(_interactionClipHash, crossFadeDuration: transitionDuration,
                normalizedTime: 0f, layerIndex: layerIndex);
            
        }

        public override void Update()
        {
            base.Update();
            if (_animationEnd)
                _player.ChangeState(PlayerState.IDLE, 0.3f); //리깅 반영을 위해 업데이트로 플래그를 감지해서 체인지 스테이트한거.
        }

        private void HandleContact(AnimationEvent animationEvent)
            => _interactionModule.CommitInInteraction();

        private void HandleAnimationEnd(AnimationEvent evt)
            => _animationEnd = true;

        
        public override void Exit()
        {
            base.Exit();
            _playerTrigger.OnInteractionContact -= HandleContact;
            _playerTrigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _controlMovement.CanManualMove = _previousManualMove;

            _interactionModule.ClearInteraction();
            _weaponSocketModule.ShowInHand();
            
        }
    }
}