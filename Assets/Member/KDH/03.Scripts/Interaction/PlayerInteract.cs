using System;
using Member.KDH._03.Scripts.NpcTalk;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteract : MonoBehaviour
    {
        public static event Action<IInteractable> OnTargetChanged;

        private PlayerInputSO playerInput;
        private IInteractable current;
        private PlayerController _player;
        private PlayerInteractionModule _interactionModule;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            playerInput = _player.PlayerInput;
        }

        private void Start()
        {
            _interactionModule = _player.GetModule<PlayerInteractionModule>();
        }

        private void OnEnable()
        {
            playerInput.OnInteractKeyPressed += Interact;
        }

        private void OnDisable()
        {
            playerInput.OnInteractKeyPressed -= Interact;
        }

        private void Interact()
        {
            if (TalkManager.IsTalking || current == null
                || _interactionModule?.IsInteracting == true)
                return;

            if (current is IAnimatedInteractable animatedTarget)
            {
                _interactionModule?.TryBeginInteraction(animatedTarget);
                return;
            }

            current.Interact();
        }

        public void SetInteractable(IInteractable interactable)
        {
            current = interactable;
            OnTargetChanged?.Invoke(current);
        }

        public void ClearInteractable(IInteractable interactable)
        {
            if (current != interactable)
                return;

            current = null;
            OnTargetChanged?.Invoke(null);
        }

        public IInteractable GetInteractableObject()
        {
            return current;
        }
    }
}
