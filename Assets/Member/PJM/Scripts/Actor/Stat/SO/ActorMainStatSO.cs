using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.SO
{
    [CreateAssetMenu(fileName = "Actor Main Stat", menuName = "PJM/Actor/Actor Main Stat", order = 0)]
    public class ActorMainStatSO : ScriptableObject, ICloneable, IStatInfluenceTarget
    {
        public delegate void ValueChangeHandler(ActorMainStatSO subStat, int currentValue, int prevValue);
        public event ValueChangeHandler OnValueChanged;
        
        private readonly Dictionary<Guid, StatInfluenceInstance> _modifiers = new();
        private readonly Dictionary<Guid, StatInfluenceInstance> _multipliers = new();
        private float _modifierTotal;
        private float _multiplierAmountTotal;

        private float Modifier => _modifierTotal;
        private float Multiplier => 1f + _multiplierAmountTotal;
        
        public int Value 
            => Mathf.RoundToInt(Mathf.Clamp((baseValue + Modifier) * Multiplier, minValue, maxValue));

        public float MaxValue => maxValue;
        public StatInfluenceValueTarget DefaultValueTarget => StatInfluenceValueTarget.MaxValue;
        
        public bool IsMax => Mathf.Approximately(baseValue, maxValue);
        public bool IsMin => Mathf.Approximately(baseValue, minValue);

        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = float.MaxValue;
        [SerializeField] private float baseValue;

        public void ResetRuntimeState()
        {
            foreach (var influence in _modifiers.Values)
                influence.MarkRemoved();
            foreach (var influence in _multipliers.Values)
                influence.MarkRemoved();
            _modifiers.Clear();
            _multipliers.Clear();
            _modifierTotal = 0f;
            _multiplierAmountTotal = 0f;
            
        }

        public void ResetForSpawn(float defaultBaseValue)
        {
            baseValue = Mathf.Clamp(defaultBaseValue, minValue, maxValue);
            ResetRuntimeState();
        }

        // 값 수정
        
        private void SetModifier(StatInfluenceInstance influence, float amount)
        {
            int prevValue = Value;
            if (_modifiers.TryGetValue(influence.Id, out StatInfluenceInstance existing))
            {
                if (existing.Amount == amount)
                    return;

                _modifierTotal -= existing.Amount;
            }

            influence.CommitAmount(amount);
            _modifiers[influence.Id] = influence;
            _modifierTotal += amount;

            TryInvokeValueChanged(Value, prevValue);
        }

        public void RemoveModifier(Guid key)
        {
            int prevValue = Value;
            
            if (!_modifiers.Remove(key, out StatInfluenceInstance influence))
                return;

            _modifierTotal -= influence.Amount;
            influence.MarkRemoved();
            
            TryInvokeValueChanged(Value, prevValue);
        }

        public void ClearModifiers()
        {
            int prevValue = Value;
            
            foreach (var influence in _modifiers.Values)
                influence.MarkRemoved();
            _modifiers.Clear();
            _modifierTotal = 0f;
            
            TryInvokeValueChanged(Value, prevValue);
        }
        
        // 값 배수

        private void SetMultiplier(StatInfluenceInstance influence, float multiplier)
        {
            if(float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier < 0)
                throw new ArgumentOutOfRangeException(nameof(multiplier));

            int prevValue = Value;
            if (_multipliers.TryGetValue(influence.Id, out StatInfluenceInstance existing))
            {
                if (existing.Amount == multiplier)
                    return;

                _multiplierAmountTotal -= existing.Amount;
            }

            influence.CommitAmount(multiplier);
            _multipliers[influence.Id] = influence;
            _multiplierAmountTotal += multiplier;
            
            TryInvokeValueChanged(Value, prevValue);
        }
        
        public void RemoveMultiplier(Guid key)
        {
            int prevValue = Value;
            
            if (!_multipliers.Remove(key, out StatInfluenceInstance influence))
                return;

            _multiplierAmountTotal -= influence.Amount;
            influence.MarkRemoved();
            
            TryInvokeValueChanged(Value, prevValue);
        }

        public void ClearMultipliers()
        {
            int prevValue = Value;
            
            foreach (var influence in _multipliers.Values)
                influence.MarkRemoved();
            _multipliers.Clear();
            _multiplierAmountTotal = 0f;
            
            TryInvokeValueChanged(Value, prevValue);
        }

        private void TryInvokeValueChanged(int cur, int prev)
        {
            if (!Mathf.Approximately(cur, prev))
            {
                OnValueChanged?.Invoke(this, cur, prev);
            }
        }
        
        void IStatInfluenceTarget.SetInfluence(StatInfluenceInstance influence, float amount)
        {
            if (!ReferenceEquals(influence.Target, this))
                throw new ArgumentException("영향의 대상 스탯이 일치하지 않습니다.", nameof(influence));

            if (influence.Type == StatInfluenceType.Add)
            {
                if (amount != Math.Truncate(amount) || amount < int.MinValue || (double)amount > int.MaxValue)
                    throw new ArgumentOutOfRangeException(nameof(amount), "메인 스탯 modifier는 정수여야 합니다.");
                SetModifier(influence, amount);
            }
            else
                SetMultiplier(influence, amount);
        }

        void IStatInfluenceTarget.RemoveInfluence(StatInfluenceInstance influence)
        {
            if (!ReferenceEquals(influence.Target, this))
                throw new ArgumentException("영향의 대상 스탯이 일치하지 않습니다.", nameof(influence));

            if (influence.Type == StatInfluenceType.Add)
                RemoveModifier(influence.Id);
            else
                RemoveMultiplier(influence.Id);
        }

        public object Clone()
        {
            return Instantiate(this);
        }
    }
}
