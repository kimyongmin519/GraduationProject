using Member.KDH._03.Scripts.NpcTalk;
using Member.KDH._03.Scripts.Shop;
using TMPro;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class PlayerInteractUI : MonoBehaviour
    {
        public GameObject box;
        public TMP_Text text;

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
            if (target != null && !TalkManager.IsTalking && !ShopUI.IsOpen)
                Show();
            else
                Hide();
        }

        private void Show()
        {
            box.SetActive(true);
            text.text = (_overrideText ?? target.GetInteractText()) + " [F]";
        }

        private void Hide()
        {
            box.SetActive(false);
        }
    }
}
