using System;
using System.Threading;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class StaminaModule : MonoBehaviour, IModule
    {

        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaRegainInterval = 0.5f;
        [SerializeField] private float staminaRegainAmount;
        [SerializeField, Min(0f)] private float staminaRegainDelay;
        
        private ModuleOwner _owner;
        private float _currentStamina;
        private double _lastRegainTime;
        public float CurrentStamina => _currentStamina;
        public float MaxStamina => maxStamina;
        public event Action<float, float> OnStaminaChanged;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
        }

        public void UseStamina(float amount)
        {
            _currentStamina -= amount;
        }

        private void Update()
        {
            if (_currentStamina < maxStamina &&
                Time.time >= _lastRegainTime + staminaRegainDelay)
            {
                _currentStamina += staminaRegainAmount;
                _lastRegainTime = Time.time;
                
                _currentStamina = Mathf.Min(maxStamina, _currentStamina);
            }
        }
    }
}
