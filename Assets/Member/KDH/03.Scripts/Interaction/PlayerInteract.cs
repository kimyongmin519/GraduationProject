using System;
using Member.KDH._03.Scripts.NpcTalk;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteract : MonoBehaviour
    {
        // 대상이 바뀌면 UI한테 알려줌 (UI가 플레이어를 직접 몰라도 됨)
        public static event Action<IInteractable> OnTargetChanged;

        private PlayerInputSO playerInput;
        private IInteractable current;

        private void Awake()
        {
            // 인스펙터에 안 넣어도 플레이어가 쓰는 입력을 그대로 가져옴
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
            // 이미 다른 물건으로 바뀌었으면 지우면 안 됨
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
