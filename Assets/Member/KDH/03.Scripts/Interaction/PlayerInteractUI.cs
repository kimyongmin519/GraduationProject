using Member.KDH._03.Scripts.NpcTalk;
using TMPro;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class PlayerInteractUI : MonoBehaviour
    {
        public PlayerInteract playerInteract;
        public GameObject box;
        public TMP_Text text;
        public Vector3 offset = new Vector3(0f, 1.5f, 0f);

        private void Update()
        {
            IInteractable interactable = playerInteract.GetInteractableObject();

            if (interactable != null && !TalkManager.Instance.IsTalking)
                Show(interactable);
            else
                Hide();
        }

        private void Show(IInteractable interactable)
        {
            box.SetActive(true);
            text.text = interactable.GetInteractText() + " [F]";
            transform.position = Camera.main.WorldToScreenPoint(interactable.GetTransform().position + offset);
        }

        private void Hide()
        {
            box.SetActive(false);
        }
    }
}
