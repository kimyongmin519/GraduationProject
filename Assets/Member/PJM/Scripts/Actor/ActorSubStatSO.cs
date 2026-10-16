using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    [CreateAssetMenu(fileName = "Actor Sub Stat", menuName = "PJM/Actor/Actor Sub Stat", order = 1)]
    public class ActorSubStatSO : ScriptableObject, ICloneable
    {
        public delegate void ValueChangeHandler(ActorSubStatSO subStat, float currentValue, float prevValue);
        public event ValueChangeHandler OnValueChanged;

        public event Action OnMaxChanged;
        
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

        private float _maxModifier;
        private readonly Dictionary<object, float> _maxModifiers = new();
        
        public float Value => Mathf.Clamp((baseValue + _modifier) * Multiplier, minValue, maxValue);

        public float MaxValue => maxValue + _maxModifier;
        
        public bool IsMax => Mathf.Approximately(baseValue, maxValue);
        public bool IsMin => Mathf.Approximately(baseValue, minValue);

        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = float.MaxValue;
        [SerializeField] private float baseValue;

        // 값 수정
        
        public void AddModifier(object key, float modifier)
        {
            float prevValue = Value;
            _modifier += modifier;
            _modifiers.TryAdd(key, modifier);

            TryInvokeValueChanged(Value, prevValue);
        }

        public void RemoveModifier(object key)
        {
            float prevValue = Value;
            
            _modifier -= _modifiers[key];
            _modifiers.Remove(key);
            
            TryInvokeValueChanged(Value, prevValue);
        }

        public void ClearModifiers()
        {
            float prevValue = Value;
            
            _modifiers.Clear();
            _modifier = 0;
            _multipliers.Clear();
            
            TryInvokeValueChanged(Value, prevValue);
        }
        
        // 값 배수

        public void AddMultiplier(object key, float multiplier)
        {
            if(float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier < 0)
                throw new ArgumentOutOfRangeException(nameof(multiplier));

            float prevValue = Value;
            _multipliers.TryAdd(key, multiplier);
            
            TryInvokeValueChanged(Value, prevValue);
        }
        
        public void RemoveMultiplier(object key)
        {
            float prevValue = Value;
            
            _multipliers.Remove(key);
            
            TryInvokeValueChanged(Value, prevValue);
        }

        public void ClearMultipliers()
        {
            float prevValue = Value;
            
            _multipliers.Clear();
            
            TryInvokeValueChanged(Value, prevValue);
        }

        // 최대값 수정
        
        public void AddMaxValueModifier(object key, float modifier)
        {
            float prev = MaxValue;
            _maxModifier += modifier;
            _maxModifiers.TryAdd(key, modifier);
            TryInvokeMaxValueChanged(MaxValue, prev);
        }

        public void RemoveMaxValueModifier(object key)
        {
            float prev = MaxValue;
            _maxModifier -= _maxModifiers[key];
            _maxModifiers.Remove(key);
            TryInvokeMaxValueChanged(MaxValue, prev);
        }

        public void ClearMaxValueModifiers()
        {
            float prev = MaxValue;
            _maxModifier = 0;
            _maxModifiers.Clear();
            TryInvokeMaxValueChanged(MaxValue, prev);
        }

        private void TryInvokeValueChanged(float currentValue, float prevValue)
        {
            if (!Mathf.Approximately(currentValue, prevValue))
            {
                OnValueChanged?.Invoke(this, currentValue, prevValue);
            }
        }
        
        private void TryInvokeMaxValueChanged(float currentValue, float prevValue)
        {
            if (!Mathf.Approximately(currentValue, prevValue))
            {
                OnMaxChanged?.Invoke();
            }
        }

        public void SetToMax()
        {
            float prev = Value;
            float prevMax = MaxValue;
            
            baseValue = maxValue;
            ClearModifiers();
            ClearMultipliers();
            
            TryInvokeValueChanged(Value, prev);
            TryInvokeMaxValueChanged(MaxValue, prevMax);
        }
        
        public object Clone()
        {
            return Instantiate(this);
        }
    }
}
