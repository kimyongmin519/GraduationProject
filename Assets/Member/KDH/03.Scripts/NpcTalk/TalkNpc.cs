using Member.KDH._03.Scripts.Interaction;
using Script.NpcTalk;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkNpc : Interactable
    {
        public TalkSO talk;
        public GameObject talkCamera;

        private void Awake()
        {
            talkCamera.SetActive(false);
        }

        public override void Interact()
        {
            TalkManager.Instance.StartTalk(this);
        }
    }
}
