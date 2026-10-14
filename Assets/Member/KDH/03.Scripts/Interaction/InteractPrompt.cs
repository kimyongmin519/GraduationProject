using Member.KDH._03.Scripts.NpcTalk;
using TMPro;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class InteractPrompt : MonoBehaviour
    {
        public static InteractPrompt Instance;

        public GameObject box;
        public TMP_Text text;

        private Interactable target;
        private Camera cam;

        private void Awake()
        {
            Instance = this;
            cam = Camera.main;
            box.SetActive(false);
        }

        // null 넣으면 숨김
        public void SetTarget(Interactable newTarget)
        {
            target = newTarget;
            if (target != null)
                text.text = target.promptText;
        }

        private void LateUpdate()
        {
            if (target == null || TalkManager.Instance.IsTalking)
            {
                box.SetActive(false);
                return;
            }

            box.SetActive(true);
            transform.position = cam.WorldToScreenPoint(target.GetPromptPosition());
        }
    }
}
