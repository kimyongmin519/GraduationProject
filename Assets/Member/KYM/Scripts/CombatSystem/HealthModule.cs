using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class HealthModule : MonoBehaviour, IModule
    {
        [SerializeField] private float maxHealth; //나중에 스탯으로 변경한다.
        [SerializeField] private float currentHealth;

        private ModuleOwner _owner;

        public event Action OnDeath;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            currentHealth = maxHealth;
        }

        public void ApplyDamage(float damageAmount)
        {
            currentHealth -= damageAmount;
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                OnDeath?.Invoke();
            }
        }
    }
}