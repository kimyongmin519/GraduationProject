using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    [CreateAssetMenu(fileName = "Actor Main Stat", menuName = "PJM/Actor/Actor Main Stat", order = 0)]
    public class ActorMainStatSO : ScriptableObject, ICloneable
    {
        public delegate void ValueChangeHandler(ActorMainStatSO subStat, int currentValue, int prevValue);
        public event ValueChangeHandler OnValueChanged;
        
        private readonly Dictionary<object, int> _modifiers = new();
        private int _modifier;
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
        
        public int Value 
            => Mathf.RoundToInt(Mathf.Clamp((baseValue + _modifier) * Multiplier, minValue, maxValue));

        public float MaxValue => maxValue;
        
        public bool IsMax => Mathf.Approximately(baseValue, maxValue);
        public bool IsMin => Mathf.Approximately(baseValue, minValue);

        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = float.MaxValue;
        [SerializeField] private float baseValue;

        public void ResetRuntimeState()
        {
            _modifiers.Clear();
            _multipliers.Clear();
            _modifier = 0;
            
        }

        public void ResetForSpawn(float defaultBaseValue)
        {
            baseValue = Mathf.Clamp(defaultBaseValue, minValue, maxValue);
            ResetRuntimeState();
        }

        // 값 수정
        
        public void AddModifier(object key, int modifier)
        {
            int prevValue = Value;
            if (_modifiers.TryAdd(key, modifier))
                _modifier += modifier;

            TryInvokeValueChanged(Value, prevValue);
        }

        public void RemoveModifier(object key)
        {
            int prevValue = Value;
            
            if (!_modifiers.Remove(key, out int modifier))
                return;

            _modifier -= modifier;
            
            TryInvokeValueChanged(Value, prevValue);
        }

        public void ClearModifiers()
        {
            int prevValue = Value;
            
            _modifiers.Clear();
            _modifier = 0;
            
            TryInvokeValueChanged(Value, prevValue);
        }
        
        // 값 배수

        public void AddMultiplier(object key, float multiplier)
        {
            if(float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier < 0)
                throw new ArgumentOutOfRangeException(nameof(multiplier));

            int prevValue = Value;
            _multipliers[key] = multiplier;
            
            TryInvokeValueChanged(Value, prevValue);
        }
        
        public void RemoveMultiplier(object key)
        {
            int prevValue = Value;
            
            if (!_multipliers.Remove(key))
                return;
            
            TryInvokeValueChanged(Value, prevValue);
        }

        public void ClearMultipliers()
        {
            int prevValue = Value;
            
            _multipliers.Clear();
            
            TryInvokeValueChanged(Value, prevValue);
        }

        private void TryInvokeValueChanged(int currentValue, int prevValue)
        {
            if (!Mathf.Approximately(currentValue, prevValue))
            {
                OnValueChanged?.Invoke(this, currentValue, prevValue);
            }
        }
        
        public object Clone()
        {
            return Instantiate(this);
        }
    }
}
