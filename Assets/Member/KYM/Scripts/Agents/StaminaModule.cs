using System;
using System.Reflection;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class StaminaModule : MonoBehaviour, IModule
    {
        [SerializeField, Min(0f)] private float maxStamina = 100f;
        [SerializeField, Min(0f)] private float staminaRegainAmount = 1f;
        [Tooltip("회복이 시작된 뒤 한 번 회복할 때마다 인터벌")]
        [SerializeField, Min(0.01f)] private float staminaRegainInterval = 0.5f;
        [Tooltip("마지막 스태미나 소모 후 첫 회복까지 기다리는 시간")]
        [SerializeField, Min(0f)] private float staminaRegainDelay;
        
        private float _currentStamina;
        private float _regainTimer;
        public float CurrentStamina => _currentStamina;
        public float MaxStamina => maxStamina;

        private ModuleOwner _owner;
        private ISkillModule _skillModule;

        public event Action<float, float> OnStaminaChanged;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            
            _currentStamina = maxStamina;
            _regainTimer = 0f;

            _skillModule = owner.GetModule<ISkillModule>();
            Debug.Assert(_skillModule != null, "StaminaModule을 사용하는 오너는 ISkillModule을 가지고 있어야합니다!");
            
            OnStaminaChanged?.Invoke(_currentStamina, maxStamina);
        }

        public bool CanUseStamina(float amount)
        {
            return amount >= 0f && (amount == 0f || _currentStamina > 0f);
        }

        public bool TryUseStamina(float amount)
        {
            if (!CanUseStamina(amount)) return false;
            if (amount == 0f) return true;

            _regainTimer = staminaRegainDelay;
            SetStamina(_currentStamina - amount);
            return true;
        }

        private void Update()
        {
            if (_currentStamina >= maxStamina || _skillModule.IsUsingSkill) return;

            _regainTimer -= Time.deltaTime;
            if (_regainTimer > 0f) return;

            //누락 방지
            int regainCount = Mathf.FloorToInt(-_regainTimer / staminaRegainInterval) + 1;
            _regainTimer += regainCount * staminaRegainInterval;
            SetStamina(_currentStamina + staminaRegainAmount * regainCount);
        }

        private void SetStamina(float value)
        {
            _currentStamina = Mathf.Clamp(value, 0f, maxStamina);
            OnStaminaChanged?.Invoke(_currentStamina, maxStamina);
        }
    }
}
