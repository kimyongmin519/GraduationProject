using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.PJM.Scripts.Actor.Stat.SO
{
    [CreateAssetMenu(fileName = "Actor Sub Stat", menuName = "PJM/Actor/Actor Sub Stat", order = 1)]
    public class ActorSubStatSO : ScriptableObject, ICloneable, IStatInfluenceTarget
    {
        [FormerlySerializedAs("influences")]
        public List<MainStatInfluence> mainStatInfluences;
        public delegate void ValueChangeHandler(ActorSubStatSO subStat, float currentValue, float prevValue);
        public event ValueChangeHandler OnMaxValueChanged;
        public event ValueChangeHandler OnValueChanged;

        [SerializeField] private StatInfluenceValueTarget defaultValueTarget = StatInfluenceValueTarget.MaxValue;
        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = float.MaxValue;
        [SerializeField] private float currentValue;

        private readonly Dictionary<Guid, StatInfluenceInstance> _runtimeInfluences = new();
        private float _currentModifierTotal;
        private float _currentMultiplierAmountTotal;
        private float _maxModifierTotal;
        private float _maxMultiplierAmountTotal;
        private bool _suppressNotifications;

        public StatInfluenceValueTarget DefaultValueTarget => defaultValueTarget;   
        public float CurrentValue => Mathf.Clamp(CalculateValue(currentValue, StatInfluenceValueTarget.CurrentValue), minValue, MaxValue);
        public float MaxValue => Mathf.Max(CalculateValue(maxValue, StatInfluenceValueTarget.MaxValue), minValue);
        public bool IsMax => Mathf.Approximately(CurrentValue, MaxValue);
        public bool IsMin => Mathf.Approximately(CurrentValue, minValue);

        private float CalculateValue(float initialValue, StatInfluenceValueTarget valueTarget)
        {
            GetInfluenceTotals(valueTarget, out float modifier, out float multiplier);
            return (initialValue + modifier) * multiplier;
        }

        private void GetInfluenceTotals(StatInfluenceValueTarget valueTarget, out float modifier, out float multiplier)
        {
            if (valueTarget == StatInfluenceValueTarget.CurrentValue)
            {
                modifier = _currentModifierTotal;
                multiplier = 1f + _currentMultiplierAmountTotal;
                return;
            }

            modifier = _maxModifierTotal;
            multiplier = 1f + _maxMultiplierAmountTotal;
        }

        /// <summary>SO의 기본 적용 대상 값을 일회성으로 변경하고 임시 influence는 즉시 해제합니다.</summary>
        public float ApplyInstantChange(float amount)
        {
            if (float.IsNaN(amount) || float.IsInfinity(amount))
                throw new ArgumentOutOfRangeException(nameof(amount));

            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            StatInfluenceValueTarget target = defaultValueTarget;
            bool changesCurrent = target == StatInfluenceValueTarget.CurrentValue;
            float previousValue = changesCurrent ? prevCurrent : prevMax;
            GetInfluenceTotals(target, out float modifier, out float multiplier);
            bool wasSuppressed = _suppressNotifications;
            StatInfluenceInstance temporary = null;
            _suppressNotifications = true;
            try
            {
                // clamp로 가려진 초과량을 제거하고, 지정한 양만큼 최종 현재값이 변하도록 환산합니다.
                float initialValue = previousValue / multiplier - modifier;
                if (changesCurrent)
                    currentValue = initialValue;
                else
                    maxValue = initialValue;

                temporary = AddInfluence(StatInfluenceType.Add, amount / multiplier, target);
                float result = changesCurrent ? CurrentValue : MaxValue;
                temporary.Remove();

                // 지속 influence를 이중 적용하지 않고 선택된 기준값에 결과를 확정합니다.
                float committedValue = result / multiplier - modifier;
                if (changesCurrent)
                    currentValue = committedValue;
                else
                    maxValue = committedValue;
            }
            finally
            {
                temporary?.Remove();
                _suppressNotifications = wasSuppressed;
            }

            NotifyChanged(prevCurrent, prevMax);
            return (changesCurrent ? CurrentValue : MaxValue) - previousValue;
        }

        /// <summary>
        /// 지속 influence를 건드리지 않고 최종 현재값을 amount만큼 변경합니다.
        /// 스태미나/마나처럼 빈번하게 변하는 값에 사용하며, 실제 반영된 변화량을 반환합니다.
        /// </summary>
        public float ChangeCurrentValue(float amount)
        {
            if (float.IsNaN(amount) || float.IsInfinity(amount))
                throw new ArgumentOutOfRangeException(nameof(amount));

            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            GetInfluenceTotals(StatInfluenceValueTarget.CurrentValue, out float modifier, out float multiplier);

            // 지속 influence가 반영된 최종값 기준으로 증감한 뒤, 원본 currentValue로 환산해 보관합니다.
            float targetCurrent = Mathf.Clamp(prevCurrent + amount, minValue, prevMax);
            currentValue = targetCurrent / multiplier - modifier;

            NotifyChanged(prevCurrent, prevMax);
            return CurrentValue - prevCurrent;
        }

        public StatInfluenceInstance AddInfluence(StatInfluenceType type, float amount,
            StatInfluenceValueTarget? valueTarget = null)
        {
            return new StatInfluenceInstance(this, type, amount, valueTarget);
        }

        void IStatInfluenceTarget.SetInfluence(StatInfluenceInstance influence, float amount)
        {
            ValidateTarget(influence);
            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            if (_runtimeInfluences.TryGetValue(influence.Id, out StatInfluenceInstance existing))
            {
                if (existing.Amount.Equals(amount))
                    return;

                RemoveFromTotals(existing);
            }

            influence.CommitAmount(amount);
            _runtimeInfluences[influence.Id] = influence;
            AddToTotals(influence);
            NotifyChanged(prevCurrent, prevMax);
        }

        void IStatInfluenceTarget.RemoveInfluence(StatInfluenceInstance influence)
        {
            ValidateTarget(influence);
            RemoveInfluence(influence.Id, influence.ValueTarget);
        }

        public void RemoveInfluence(Guid id, StatInfluenceValueTarget? valueTarget = null)
        {
            StatInfluenceValueTarget target = valueTarget ?? defaultValueTarget;
            if (!_runtimeInfluences.TryGetValue(id, out StatInfluenceInstance influence) || influence.ValueTarget != target)
                return;

            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            _runtimeInfluences.Remove(id);
            RemoveFromTotals(influence);
            influence.MarkRemoved();
            NotifyChanged(prevCurrent, prevMax);
        }

        public void ClearInfluences(StatInfluenceValueTarget? valueTarget = null)
        {
            ClearInfluencesOfType(valueTarget ?? defaultValueTarget, null);
        }

        private void ClearInfluencesOfType(StatInfluenceValueTarget valueTarget, StatInfluenceType? type)
        {
            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            var removedIds = new List<Guid>();
            foreach (StatInfluenceInstance influence in _runtimeInfluences.Values)
            {
                if (influence.ValueTarget != valueTarget || (type.HasValue && influence.Type != type.Value))
                    continue;

                RemoveFromTotals(influence);
                influence.MarkRemoved();
                removedIds.Add(influence.Id);
            }

            foreach (Guid id in removedIds)
                _runtimeInfluences.Remove(id);

            NotifyChanged(prevCurrent, prevMax);
        }

        // 인자 없이 호출하면 스폰 초기화를 위해 모든 influence를 해제합니다.
        public void ResetRuntimeState()
        {
            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            foreach (StatInfluenceInstance influence in _runtimeInfluences.Values)
                influence.MarkRemoved();
            _runtimeInfluences.Clear();
            _currentModifierTotal = 0f;
            _currentMultiplierAmountTotal = 0f;
            _maxModifierTotal = 0f;
            _maxMultiplierAmountTotal = 0f;
            NotifyChanged(prevCurrent, prevMax);
        }

        public void ResetRuntimeState(StatInfluenceValueTarget valueTarget)
        {
            ClearInfluences(valueTarget);
        }

        public void ResetForSpawn(float defaultCurrentValue)
        {
            ResetRuntimeState();
            InitializeValue(defaultCurrentValue, StatInfluenceValueTarget.CurrentValue);
        }

        internal void InitializeValue(float value, StatInfluenceValueTarget valueTarget)
        {
            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            if (valueTarget == StatInfluenceValueTarget.CurrentValue)
                currentValue = Mathf.Clamp(value, minValue, MaxValue);
            else
                maxValue = Mathf.Max(value, minValue);
            NotifyChanged(prevCurrent, prevMax);
        }

        private void NotifyChanged(float prevCurrent, float prevMax)
        {
            if (_suppressNotifications)
                return;

            if (!Mathf.Approximately(MaxValue, prevMax))
                OnMaxValueChanged?.Invoke(this, MaxValue, prevMax);
            if (!Mathf.Approximately(CurrentValue, prevCurrent))
                OnValueChanged?.Invoke(this, CurrentValue, prevCurrent);
        }

        private void ValidateTarget(StatInfluenceInstance influence)
        {
            if (!ReferenceEquals(influence.Target, this))
                throw new ArgumentException("영향의 대상 스탯이 일치하지 않습니다.", nameof(influence));
        }

        private void AddToTotals(StatInfluenceInstance influence)
        {
            float amount = influence.Amount;
            if (influence.ValueTarget == StatInfluenceValueTarget.CurrentValue)
            {
                if (influence.Type == StatInfluenceType.Add)
                    _currentModifierTotal += amount;
                else
                    _currentMultiplierAmountTotal += amount;
                return;
            }

            if (influence.Type == StatInfluenceType.Add)
                _maxModifierTotal += amount;
            else
                _maxMultiplierAmountTotal += amount;
        }

        private void RemoveFromTotals(StatInfluenceInstance influence)
        {
            float amount = influence.Amount;
            if (influence.ValueTarget == StatInfluenceValueTarget.CurrentValue)
            {
                if (influence.Type == StatInfluenceType.Add)
                    _currentModifierTotal -= amount;
                else
                    _currentMultiplierAmountTotal -= amount;
                return;
            }

            if (influence.Type == StatInfluenceType.Add)
                _maxModifierTotal -= amount;
            else
                _maxMultiplierAmountTotal -= amount;
        }

        public object Clone() => Instantiate(this);
    }
}
