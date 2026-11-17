using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class LockedDoor : MonoBehaviour, IInteractable
    {
        public Door door;
        public KeyItemDataSO needKey;

        public void Interact()
        {
            if (door.IsOpen || !HasKey())
                return;

            InventoryManager.Instance.RemoveItem(needKey);
            door.Open();
            GetComponent<SphereCollider>().enabled = false;
            GetComponent<InteractTrigger>().enabled = false;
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

        private bool HasKey()
        {
            return needKey != null && InventoryManager.Instance.HasItem(needKey);
        }
    }
}
