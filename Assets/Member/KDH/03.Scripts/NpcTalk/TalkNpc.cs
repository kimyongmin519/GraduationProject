using Script.Interaction;
using UnityEngine;

namespace Script.NpcTalk
{
    public class TalkNpc : MonoBehaviour, IInteractable
    {
        public TalkSO talk;
        public GameObject talkCamera;
        public Transform promptPoint;

        public string PromptText
        {
            get { return "대화하기 [F]"; }
        }

        public Transform PromptPoint
        {
            get { return promptPoint; }
        }

        private void Awake()
        {
            talkCamera.SetActive(false);
        }

        public void Interact()
        {
            TalkManager.Instance.StartTalk(this);
        }
    }
}
