using System;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem.SaveObjs
{
    public class SaveActiveObj : MonoBehaviour, ISaveable
    {
        [field:SerializeField] public SaveIdDataSO SaveId { get; private set; }
        private bool _isActive = true;

        private void Start()
        {
            Refresh();
        }

        public string GetSaveData()
        {
            return _isActive.ToString();
        }
        
        public void SetIsActive(bool value)
        {
            _isActive = value;
            Refresh();
        }

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool isActive))
            {
                _isActive = isActive;
            }
            Refresh();
        }

        private void Refresh()
        {
            gameObject.SetActive(_isActive);
        }
    }
}