using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEngine;
using UnityEngine.Purchasing.MiniJSON;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem.SaveObjs
{
    [RequireComponent(typeof(Animator))]
    public class SaveAnimateObj : MonoBehaviour, ISaveable
    {
        [field:SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [SerializeField] private AnimParamSO isOnParam;
        private bool _isOn = false;
        
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Start()
        {
            Refresh();
        }

        public void SetIsOn(bool value)
        {
            _isOn = value;
            Refresh();
        }

        private void Refresh()
        {
            if (_isOn)
            {
                _animator.Play(isOnParam.ParamHash);
            }
        }
        
        public string GetSaveData()
        {
            return _isOn.ToString();
        }

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool isOn))
                _isOn = isOn;
            Refresh();
        }
    }
}