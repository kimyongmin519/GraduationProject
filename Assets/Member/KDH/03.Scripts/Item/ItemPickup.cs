using System;
using Member.KDH._03.Scripts.Interaction;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.Item
{
    public class ItemPickup : MonoBehaviour, IInteractable
    {
        public static event Action<AbstractItemDataSO> OnItemPicked;

        public AbstractItemDataSO item;
        public int count = 1;

        public void Interact()
        {
            PickUp();
        }

        public string GetInteractText()
        {
            return item.itemName + " 줍기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        private void PickUp()
        {
            InventoryManager.Instance.AddItem(item, count);
            OnItemPicked?.Invoke(item);
            Destroy(gameObject);
        }
    }
}
