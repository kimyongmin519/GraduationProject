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

        public Interactable Target { get; private set; }

        private Camera cam;

        private void Awake()
        {
            Instance = this;
            cam = Camera.main;
            box.SetActive(false);
        }

        public void Show(Interactable target)
        {
            Target = target;
            text.text = target.promptText;
        }

        public void Hide(Interactable target)
        {
            // 다른 물건으로 이미 바뀐 상태면 끄면 안 됨
            if (Target != target)
                return;

            Target = null;
        }

        private void LateUpdate()
        {
            if (Target == null || TalkManager.Instance.IsTalking)
            {
                box.SetActive(false);
                return;
            }

            box.SetActive(true);
            transform.position = cam.WorldToScreenPoint(Target.promptPoint.position);
        }
    }
}
