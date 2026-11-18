using System;
using Member.KDH._03.Scripts.Interaction;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEngine;

namespace Member.KDH._03.Scripts.Item
{
    public class ItemPickup : MonoBehaviour, IInteractable, ISaveable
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
            _isPicked = true;
            Refresh();
        }

        private void Refresh()
        {
            if (_isPicked)
            {
                gameObject.SetActive(false);
            }
        }

        #region 세이브 관련
        
        [field:SerializeField] public SaveIdDataSO SaveId { get; private set; }
        
        private bool _isPicked = false;
        public string GetSaveData()
        {
            return _isPicked.ToString();
        }

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool isPicked))
                _isPicked = isPicked;
            Refresh();
        }

        #endregion
    }
}
