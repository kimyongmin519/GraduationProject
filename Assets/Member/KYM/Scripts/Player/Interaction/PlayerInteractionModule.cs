using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Interaction
{
    public class PlayerInteractionModule : MonoBehaviour, IModule
    {
        private PlayerController _player;
        private PlayerControlModule _controlModule;
        private bool _interactionCommited;

        private IAnimatedInteractable _target;
        public IAnimatedInteractable Target
        {
            get => _target;
            private set
            {
                if (_target == value) return;

                _target = value;
                OnInteractionStateChanged?.Invoke();
            }
        } 
        public bool IsInteracting => Target != null;

        public event Action OnInteractionStateChanged;
        
        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            _controlModule = owner.GetModule<PlayerControlModule>();
        }

        public bool TryBeginInteraction(IAnimatedInteractable target)
        {
            if (target == null || IsInteracting || _player.IsDead
                || !_player.IsLocomotionState || _controlModule.IsLocked)
                return false;
            
            if (!target.CanInteract())
                return false;

            Target = target;
            _player.ChangeState(PlayerState.INTERACT, 0.25f);
            return true;
        }

        public void CommitInInteraction()
        {
            if (Target == null || _interactionCommited || !Target.CanInteract())
                return;

            _interactionCommited = true;
            Target.Interact();
        }

        public void ClearInteraction()
        {
            Target = null;
            _interactionCommited = false;
        }
    }
}