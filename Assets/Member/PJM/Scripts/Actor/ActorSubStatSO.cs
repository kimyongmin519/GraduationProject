using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    [CreateAssetMenu(fileName = "Actor Sub Stat", menuName = "PJM/Actor/Actor Sub Stat", order = 1)]
    public class ActorSubStatSO : ScriptableObject, ICloneable
    {
        public List<MainStatInfluence> influences;
        public delegate void ValueChangeHandler(ActorSubStatSO subStat, float currentValue, float prevValue);
        public event ValueChangeHandler OnMaxValueChanged;
        public event ValueChangeHandler OnValueChanged;
        
        private readonly Dictionary<object, float> _modifiers = new();
        private float _modifier;
        private readonly Dictionary<object, float> _multipliers = new();
        private float Multiplier
        {
            get
            {
                float val = 1;
                foreach (var modifier in _multipliers.Values)
                    val += modifier;
                return val;
            }
        }
        
        public float CurrentValue
        {
            get => currentValue;
            set
            {
                float prev = currentValue;
                currentValue = Mathf.Clamp(value, minValue, MaxValue);
                TryInvokeValueChanged(currentValue, prev);
            }    
        }
        public float MaxValue 
            => Mathf.Max((maxValue + _modifier) * Multiplier, minValue);
        
        public bool IsMax => Mathf.Approximately(CurrentValue, MaxValue);
        public bool IsMin => Mathf.Approximately(CurrentValue, minValue);

        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = float.MaxValue;
        [SerializeField] private float currentValue;

        public void ResetRuntimeState()
        {
            _modifiers.Clear();
            _multipliers.Clear();
            _modifier = 0;
        }

        public void ResetForSpawn(float defaultCurrentValue)
        {
            ResetRuntimeState();
            currentValue = Mathf.Clamp(defaultCurrentValue, minValue, MaxValue);
        }

        // 값 수정
        
        public void AddModifier(object key, float modifier)
        {
            float prevValue = MaxValue;
            if (_modifiers.TryAdd(key, modifier))
                _modifier += modifier;

            TryInvokeMaxValueChanged(MaxValue, prevValue);
        }

        public void RemoveModifier(object key)
        {
            float prevValue = MaxValue;
            
            if (!_modifiers.Remove(key, out float modifier))
                return;

            _modifier -= modifier;
            
            TryInvokeMaxValueChanged(MaxValue, prevValue);
        }

        public void ClearModifiers()
        {
            float prevValue = MaxValue;
            
            _modifiers.Clear();
            _modifier = 0;
            
            TryInvokeMaxValueChanged(MaxValue, prevValue);
        }
        
        // 값 배수

        public void AddMultiplier(object key, float multiplier)
        {
            if(float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier < 0)
                throw new ArgumentOutOfRangeException(nameof(multiplier));

            float prevValue = MaxValue;
            _multipliers[key] = multiplier;
            
            TryInvokeMaxValueChanged(MaxValue, prevValue);
        }
        
        public void RemoveMultiplier(object key)
        {
            float prevValue = MaxValue;
            
            if (!_multipliers.Remove(key))
                return;
            
            TryInvokeMaxValueChanged(MaxValue, prevValue);
        }

        public void ClearMultipliers()
        {
            float prevValue = MaxValue;
            
            _multipliers.Clear();
            
            TryInvokeMaxValueChanged(MaxValue, prevValue);
        }

        private void TryInvokeValueChanged(float cur, float prev)
        {
            if (!Mathf.Approximately(cur, prev))
            {
                OnValueChanged?.Invoke(this, cur, prev);
            }
        }
        
        private void TryInvokeMaxValueChanged(float cur, float prev)
        {
            if (!Mathf.Approximately(cur, prev))
            {
                OnMaxValueChanged?.Invoke(this, cur, prev);
            }
        }
        
        public object Clone()
        {
            return Instantiate(this);
        }
    }
}
