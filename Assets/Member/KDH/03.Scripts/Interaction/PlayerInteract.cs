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
        public static event Action<IInteractable, string> OnTargetChanged;

        private PlayerInputSO playerInput;
        private IInteractable current;
        private PlayerController _player;
        private PlayerInteractionModule _interactionModule;
        public PlayerController Player => _player;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            OnTargetChanged = null;
        }

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            playerInput = _player.PlayerInput;
        }

        private void OnEnable()
        {
            playerInput.OnInteractKeyPressed += Interact;

            if (_interactionModule != null)
            {
                _interactionModule.OnInteractionStateChanged += RefreshInteractUI;
                RefreshInteractUI();
            }
        }

        private void Start()
        {
            _interactionModule = _player.GetModule<PlayerInteractionModule>();
            if (_interactionModule != null)
                _interactionModule.OnInteractionStateChanged += RefreshInteractUI; //의존성 때문에 나중에 인터랙션 모듈과 인터랙트를 합쳐야한다. by.김용민
        }

        private void OnDisable()
        {
            playerInput.OnInteractKeyPressed -= Interact;

            if (_interactionModule != null)
                _interactionModule.OnInteractionStateChanged -= RefreshInteractUI;
        }

        private void Interact()
        {
            if (TalkManager.IsTalking) return;

            if (_player.IsResting)
            {
                _player.TryStandFromRest();
                return;
            }

            if (current == null || _interactionModule?.IsInteracting == true)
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
            RefreshInteractUI();
        }

        public void ClearInteractable(IInteractable interactable)
        {
            if (current != interactable)
                return;

            current = null;
            RefreshInteractUI();
        }

        public IInteractable GetInteractableObject()
        {
            return current;
        }

        private void RefreshInteractUI()
        {
            if (_player.CanStandFromRest)
            {
                OnTargetChanged?.Invoke(_interactionModule.Target, "일어서기");
                return;
            }

            IInteractable visibleTarget = _interactionModule?.IsInteracting == true
                ? null
                : current;

            OnTargetChanged?.Invoke(visibleTarget, null);
        }
    }
}
