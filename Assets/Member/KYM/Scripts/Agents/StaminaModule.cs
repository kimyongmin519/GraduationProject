using System;
using System.Threading;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class StaminaModule : MonoBehaviour, IModule
    {

        [SerializeField] private float maxStamina;
        [SerializeField] private float staminaRegainInterval;
        [SerializeField] private float staminaRegainAmount;
        [SerializeField] private bool useStaminaRegainDelay;
        [SerializeField, Min(0f)] private float staminaRegainDelay;
        
        private ModuleOwner _owner;
        private float _currentStamina;
        private CancellationTokenSource _regainCancellation;

        public event Action<float, float> OnStaminaChanged;

        public void Initialize(ModuleOwner owner)
        {
            
        }
    }
}