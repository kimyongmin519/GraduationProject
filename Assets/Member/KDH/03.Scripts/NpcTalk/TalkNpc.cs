using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkNpc : MonoBehaviour, IAnimatedInteractable
    {
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }

        public TalkSO talk;
        public GameObject talkCamera;

        private void Awake()
        {
            talkCamera.SetActive(false);
        }

        public bool CanInteract()
        {
            return InteractionPoint != null && InteractAnimParam != null
                && !TalkManager.IsTalking;
        }

        public void Interact()
        {
            if (!CanInteract())
                return;

            TalkManager.Instance.StartTalk(this);
        }
        
        public Pose GetInteractionPose(Vector3 playerPos)
        {
            return new Pose(InteractionPoint.position, InteractionPoint.rotation);
        }

        public string GetInteractText()
        {
            return "대화하기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        public Pose GetInteractionPose(Vector3 playerPos)
        {
            return new Pose(InteractionPoint.position, InteractionPoint.rotation);
        }
    }
}
