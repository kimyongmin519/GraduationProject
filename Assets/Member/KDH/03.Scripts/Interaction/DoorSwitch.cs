using LitMotion;
using LitMotion.Extensions;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class DoorSwitch : MonoBehaviour, IAnimatedInteractable
    {
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }

        public Transform door;
        public KeyItemDataSO needKey;
        public float height = 3f;
        public float time = 1f;

        [Header("Switch")]
        public Transform lever;
        public float pullAmount = -60f;
        public float pullTime = 1.2f;
        public Ease pullEase = Ease.InOutSine;
        public float switchShakePower = 3f;
        public int switchShakeCount = 30;
        public float doorDelay = 0.3f;

        [Header("LMotion")]
        public float shakePower = 0.05f;
        public int shakeCount = 25;

        private bool isOpen;
        private Quaternion switchStart;
        private float switchAngle;
        private float switchShake;

        public Ease ease;

        public Pose GetInteractionPose(Vector3 playerPos)
        {
            return new Pose(GetTransform().position, GetTransform().rotation);
        }

        public bool CanInteract()
        {
            return InteractionPoint != null && InteractAnimParam != null
                && !isOpen && HasKey();
        }
        
        

        public void Interact()
        {
            if (!CanInteract())
                return;

            if (needKey != null)
                InventoryManager.Instance.RemoveItem(needKey);

            isOpen = true;
            OpenDoor();
            GetComponentInChildren<InteractTrigger>().gameObject.SetActive(false);
        }

        public string GetInteractText()
        {
            if (!HasKey())
                return "열쇠 필요";

            return "문 열기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        public Pose GetInteractionPose(Vector3 playerPos)
        {
            return new Pose(InteractionPoint.position, InteractionPoint.rotation);
        }

        private bool HasKey()
        {
            if (needKey == null)
                return true;

            return InventoryManager.Instance.HasItem(needKey);
        }

        private void OpenDoor()
        {
            switchStart = lever.localRotation;

            Vector3 doorStart = door.localPosition;

            LSequence.Create()
                .Insert(0f, LMotion.Create(0f, pullAmount, pullTime)
                    .WithEase(pullEase)
                    .Bind(angle => { switchAngle = angle; UpdateSwitch(); }))
                .Insert(0f, LMotion.Shake.Create(0f, switchShakePower, pullTime)
                    .WithFrequency(switchShakeCount)
                    .WithDampingRatio(1f)
                    .Bind(shake => { switchShake = shake; UpdateSwitch(); }))
                .Insert(doorDelay, LMotion.Create(doorStart.y, doorStart.y + height, time)
                    .WithEase(ease)
                    .BindToLocalPositionY(door))
                .Insert(doorDelay, LMotion.Shake.Create(doorStart.x, shakePower, time)
                    .WithFrequency(shakeCount)
                    .WithDampingRatio(0f)
                    .BindToLocalPositionX(door))
                .Run();
        }

        private void UpdateSwitch()
        {
            lever.localRotation = switchStart * Quaternion.AngleAxis(switchAngle + switchShake, Vector3.right);
        }
    }
}
