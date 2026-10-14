using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class HealthModule : MonoBehaviour, IModule
    {
        [SerializeField] private float maxHealth; //나중에 스탯으로 변경한다.
        [SerializeField] private float currentHealth;

        [field: SerializeField] public bool IsInvincible { get; set; }

        private ModuleOwner _owner;

        public event Action OnDeath;
        public event Action<float, float> OnHealthChanged;
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void ApplyDamage(float damageAmount)
        {
            if (IsInvincible) return;

            currentHealth = Mathf.Clamp(currentHealth - damageAmount, 0f, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                OnDeath?.Invoke();
            }
        }
    }
}
