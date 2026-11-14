using Member.KDH._03.Scripts.NpcTalk;
using TMPro;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class PlayerInteractUI : MonoBehaviour
    {
        public GameObject box;
        public TMP_Text text;
        public Vector3 offset = new Vector3(0f, 1.5f, 0f);

        private IInteractable target;
        private string _overrideText;

        private void Awake()
        {
            box.SetActive(false);
        }

        private void OnEnable()
        {
            PlayerInteract.OnTargetChanged += SetTarget;
        }

        private void OnDisable()
        {
            PlayerInteract.OnTargetChanged -= SetTarget;
        }

        private void SetTarget(IInteractable interactable, string overrideText)
        {
            target = interactable;
            _overrideText = overrideText;
        }

        private void LateUpdate()
        {
            if (target != null && !TalkManager.IsTalking)
                Show();
            else
                Hide();
        }

        private void Show()
        {
            box.SetActive(true);
            text.text = (_overrideText ?? target.GetInteractText()) + " [F]";
            box.transform.position = Camera.main.WorldToScreenPoint(target.GetTransform().position + offset);
        }

        private void Hide()
        {
            box.SetActive(false);
        }
    }
}
