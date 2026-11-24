using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class LockedDoor : MonoBehaviour, IInteractable, ISaveable
    {
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }

        public Door door;
        public KeyItemDataSO needKey;

        private void Start()
        {
            Refresh();
        }

        public void Interact()
        {
            if (door.IsOpen || !HasKey())
                return;

            InventoryManager.Instance.RemoveItem(needKey);

            InteractTrigger trigger = GetComponent<InteractTrigger>();
            if (trigger.Player != null)
                door.OpenAwayFrom(trigger.Player.transform.position);
            else
                door.Open();

            Refresh();
        }

        public string GetSaveData()
        {
            return door.IsOpen.ToString();
        }

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool isOpen))
                door.RestoreOpenState(isOpen);

            Refresh();
        }

        private void Refresh()
        {
            bool canUse = !door.IsOpen;
            GetComponent<SphereCollider>().enabled = canUse;
            GetComponent<InteractTrigger>().enabled = canUse;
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
