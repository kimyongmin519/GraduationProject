using Member.KDH._03.Scripts.NpcTalk;
using Member.KYM.Scripts.Player;
using Script.NpcTalk;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        public PlayerInputSO playerInput;

        private void OnEnable()
        {
            playerInput.OnInteractKeyPressed += PressKey;
        }

        private void OnDisable()
        {
            playerInput.OnInteractKeyPressed -= PressKey;
        }

        private void PressKey()
        {
            if (TalkManager.Instance.IsTalking)
                return;

            Interactable target = InteractPrompt.Instance.Target;
            if (target == null)
                return;

            target.Interact();
        }
    }
}
