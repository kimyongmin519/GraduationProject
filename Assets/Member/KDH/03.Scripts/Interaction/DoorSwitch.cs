using LitMotion;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class DoorSwitch : MonoBehaviour, IAnimatedInteractable
    {
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }

        public Door door;
        public float doorDelay = 0.3f;

        [Header("Switch")]
        public Transform lever;
        public float pullAmount = -60f;
        public float pullTime = 1.2f;
        public Ease pullEase = Ease.InOutSine;
        public float switchShakePower = 3f;
        public int switchShakeCount = 30;

        private bool isPulled;
        private Quaternion switchStart;
        private float switchAngle;
        private float switchShake;

        public Pose GetInteractionPose(Vector3 playerPos)
        {
            return new Pose(InteractionPoint.position, InteractionPoint.rotation);
        }

        public bool CanInteract()
        {
            return InteractionPoint != null && InteractAnimParam != null && !isPulled;
        }

        public void Interact()
        {
            if (!CanInteract())
                return;

            isPulled = true;
            PullLever();
            door.Open(doorDelay);
            GetComponent<SphereCollider>().enabled = false;
            GetComponent<InteractTrigger>().enabled = false;
        }

        public string GetInteractText()
        {
            return "레버 당기기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        private void PullLever()
        {
            switchStart = lever.localRotation;

            LSequence.Create()
                .Insert(0f, LMotion.Create(0f, pullAmount, pullTime)
                    .WithEase(pullEase)
                    .Bind(angle => { switchAngle = angle; UpdateSwitch(); }))
                .Insert(0f, LMotion.Shake.Create(0f, switchShakePower, pullTime)
                    .WithFrequency(switchShakeCount)
                    .WithDampingRatio(1f)
                    .Bind(shake => { switchShake = shake; UpdateSwitch(); }))
                .Run();
        }

        private void UpdateSwitch()
        {
            lever.localRotation = switchStart * Quaternion.AngleAxis(switchAngle + switchShake, Vector3.right);
        }
    }
}
