using Member.KDH._03.Scripts.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkNpc : MonoBehaviour, IInteractable
    {
        public TalkSO talk;
        public GameObject talkCamera;

        private void Awake()
        {
            talkCamera.SetActive(false);
        }

        public void Interact()
        {
            if (TalkManager.IsTalking)
                return;

            TalkManager.Instance.StartTalk(this);
        }

        public string GetInteractText()
        {
            return "대화하기";
        }

        public Transform GetTransform()
        {
            return transform;
        }
    }
}
