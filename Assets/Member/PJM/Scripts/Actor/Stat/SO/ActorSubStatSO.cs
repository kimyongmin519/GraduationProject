using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.SO
{
    [CreateAssetMenu(fileName = "Actor Sub Stat", menuName = "PJM/Actor/Actor Sub Stat", order = 1)]
    public class ActorSubStatSO : ScriptableObject, ICloneable, IStatInfluenceTarget
    {
        public List<MainStatInfluence> influences;
        public delegate void ValueChangeHandler(ActorSubStatSO subStat, float currentValue, float prevValue);
        public event ValueChangeHandler OnMaxValueChanged;
        public event ValueChangeHandler OnValueChanged;

        [SerializeField] private StatInfluenceValueTarget defaultValueTarget = StatInfluenceValueTarget.MaxValue;
        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = float.MaxValue;
        [SerializeField] private float currentValue;

        private readonly Dictionary<Guid, StatInfluenceInstance> _influences = new();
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
            modifier = 0f;
            multiplier = 1f;
            foreach (StatInfluenceInstance influence in _influences.Values)
            {
                if (influence.ValueTarget != valueTarget)
                    continue;

                if (influence.Type == StatInfluenceType.Modifier)
                    modifier += influence.Amount;
                else
                    multiplier += influence.Amount;
            }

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

                temporary = AddInfluence(StatInfluenceType.Modifier, amount / multiplier, target);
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
            influence.CommitAmount(amount);
            _influences[influence.Id] = influence;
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
            if (!_influences.TryGetValue(id, out StatInfluenceInstance influence) || influence.ValueTarget != target)
                return;

            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            _influences.Remove(id);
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
            foreach (StatInfluenceInstance influence in _influences.Values)
            {
                if (influence.ValueTarget != valueTarget || (type.HasValue && influence.Type != type.Value))
                    continue;

                influence.MarkRemoved();
                removedIds.Add(influence.Id);
            }

            foreach (Guid id in removedIds)
                _influences.Remove(id);

            NotifyChanged(prevCurrent, prevMax);
        }

        // 인자 없이 호출하면 스폰 초기화를 위해 모든 influence를 해제합니다.
        public void ResetRuntimeState()
        {
            float prevCurrent = CurrentValue;
            float prevMax = MaxValue;
            foreach (StatInfluenceInstance influence in _influences.Values)
                influence.MarkRemoved();
            _influences.Clear();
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

        public object Clone() => Instantiate(this);
    }
}
