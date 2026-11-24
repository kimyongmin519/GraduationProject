using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkNpc : MonoBehaviour, IInteractable
    {
        public TalkSO talk;
        public GameObject talkCamera;

        private Agent owner;

        private void Awake()
        {
            talkCamera.SetActive(false);

            owner = GetComponentInParent<Agent>();
            if (owner != null)
                owner.OnDeath.AddListener(OnOwnerDeath);
        }

        private void OnDestroy()
        {
            if (owner != null)
                owner.OnDeath.RemoveListener(OnOwnerDeath);
        }

        public void Interact()
        {
            if (TalkManager.IsTalking || IsDead())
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

        private bool IsDead()
        {
            return owner != null && owner.IsDead;
        }

        private void OnOwnerDeath()
        {
            InteractTrigger trigger = GetComponentInChildren<InteractTrigger>(true);
            if (trigger != null)
                trigger.gameObject.SetActive(false);
        }
    }
}
