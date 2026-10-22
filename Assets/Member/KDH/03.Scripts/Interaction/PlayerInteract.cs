using System;
using Member.KDH._03.Scripts.NpcTalk;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteract : MonoBehaviour
    {
        public static event Action<IInteractable> OnTargetChanged;

        private PlayerInputSO playerInput;
        private IInteractable current;

        private void Awake()
        {
            playerInput = GetComponent<PlayerController>().PlayerInput;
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
            if (TalkManager.IsTalking)
                return;

            if (current != null)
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
