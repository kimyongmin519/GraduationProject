using Member.KDH._03.Scripts.Interaction;
using Member.KDH._03.Scripts.NpcTalk;
using UnityEngine;

namespace Script.NpcTalk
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
