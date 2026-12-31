using System;
using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KDH._03.Scripts.Item
{
    public class ItemPickup : MonoBehaviour, IInteractable, ISaveable
    {
        public static event Action<AbstractItemDataSO> OnItemPicked;

        public AbstractItemDataSO item;
        public int count = 1;

        [SerializeField] private GameEventChannelSO playerChannel;

        public UnityEvent OnItemPickedUnityEvt;

        public bool CanPickUp => !_isPicked && item != null && count > 0 && item.maxStack > 0;
        public bool IsPicked => _isPicked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            OnItemPicked = null;
        }

        public void Interact()
        {
            if (!CanPickUp) return;
            playerChannel.RaiseEvent(PlayerEvents.PickUpItem.InitData(this));
        }

        public string GetInteractText()
        {
            return (string.IsNullOrEmpty(item.AssetName) ? item.name : item.AssetName) + " 줍기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        public void PickUpComplete(bool success)
        {
            if (!success || _isPicked) return;

            _isPicked = true;
            Refresh();
            OnItemPicked?.Invoke(item);
            OnItemPickedUnityEvt?.Invoke();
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
