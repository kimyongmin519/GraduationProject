using LitMotion;
using LitMotion.Extensions;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class LockedDoor : MonoBehaviour, IInteractable
    {
        public Transform door;
        public KeyItemDataSO key;
        public bool useKey = true;

        public float height = 3f;
        public float time = 1f;

        [Header("LMotion")]
        public float shakePower = 0.05f;
        public int shakeCount = 25;

        public Ease ease;

        private bool isOpen;

        public void Interact()
        {
            if (isOpen)
                return;

            if (!InventoryManager.Instance.HasItem(key))
                return;

            if (useKey)
                InventoryManager.Instance.RemoveItem(key);

            isOpen = true;
            OpenDoor();

            InteractTrigger trigger = GetComponentInChildren<InteractTrigger>();
            if (trigger != null)
            {
                trigger.GetComponent<Collider>().enabled = false;
                trigger.enabled = false;
            }
        }

        public string GetInteractText()
        {
            if (InventoryManager.Instance.HasItem(key))
                return key.itemName + "문 열기";

            return "잠겨 있는";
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
