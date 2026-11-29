using System;
using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkNpc : MonoBehaviour, IInteractable
    {
        public TalkSO talk;
        public GameObject talkCamera;
        public bool shoulderView;
        public Transform lookPoint;

        public event Action<int> OnChoice;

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

        public void SetupShoulderView(Transform player)
        {
            Vector3 target = lookPoint != null ? lookPoint.position : transform.position + Vector3.up * 1.5f;
            Vector3 direction = target - player.position;
            direction.y = 0f;
            direction.Normalize();
            player.rotation = Quaternion.LookRotation(direction);

            Vector3 right = Vector3.Cross(Vector3.up, direction);
            talkCamera.transform.position = player.position - direction * 1.8f + Vector3.up * 1.9f + right * 0.6f;
            talkCamera.transform.LookAt(target);
        }

        public void Choose(int index)
        {
            OnChoice?.Invoke(index);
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
