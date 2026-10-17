using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class DoorSwitch : MonoBehaviour, IInteractable
    {
        public Transform door;
        public float height = 3f;
        public float time = 1f;

        [Header("LMotion")]
        public float shakePower = 0.05f;
        public int shakeCount = 25;

        private bool isOpen;

        public Ease ease;

        public void Interact()
        {
            if (isOpen)
                return;

            isOpen = true;
            OpenDoor();
        }

        public string GetInteractText()
        {
            return "문 열기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        private void OpenDoor()
        {
            Vector3 start = door.position;

            LMotion.Create(start.y, start.y + height, time)
                .WithEase(ease)
                .BindToPositionY(door);

            LMotion.Shake.Create(start.x, shakePower, time)
                .WithFrequency(shakeCount)
                .WithDampingRatio(0f)
                .BindToPositionX(door);
        }
    }
}
