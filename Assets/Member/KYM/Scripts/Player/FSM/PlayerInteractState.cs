using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerInteractState : AbstractPlayerState
    {
        private PlayerInteractionModule _interactionModule;
        private PlayerMover _playerMover;
        private PlayerAnimateTrigger _playerTrigger;

        private bool _previousManualMove;
        private int _interactionClipHash;
        
        public PlayerInteractState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
            _interactionModule = agent.GetModule<PlayerInteractionModule>();
            _playerMover = agent.GetModule<PlayerMover>();
            _playerTrigger = agent.GetModule<PlayerAnimateTrigger>();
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
            _playerMover.Teleport(point.position, point.rotation);

            _playerTrigger.OnInteractionContact += HandleContact;
            _playerTrigger.OnAnimationEndDetailed += HandleAnimationEnd;

            _renderer.PlayClip(_interactionClipHash, crossFadeDuration: transitionDuration,
                normalizedTime: 0f, layerIndex: layerIndex);    
        }
        private void HandleContact(AnimationEvent animationEvent)
            => _interactionModule.CommitInInteraction();
        
        private void HandleAnimationEnd(AnimationEvent obj)
            => _player.ChangeState(PlayerState.IDLE, 0.2f);

        
        public override void Exit()
        {
            _playerTrigger.OnInteractionContact -= HandleContact;
            _playerTrigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _controlMovement.CanManualMove = _previousManualMove;
            _interactionModule.ClearInteraction();
            base.Exit();
        }
    }
}