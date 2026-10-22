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

        public StatInfluenceValueTarget DefaultValueTarget => defaultValueTarget;
        public float CurrentValue => Mathf.Clamp(CalculateValue(currentValue, StatInfluenceValueTarget.CurrentValue), minValue, MaxValue);
        public float MaxValue => Mathf.Max(CalculateValue(maxValue, StatInfluenceValueTarget.MaxValue), minValue);
        public bool IsMax => Mathf.Approximately(CurrentValue, MaxValue);
        public bool IsMin => Mathf.Approximately(CurrentValue, minValue);

        private float CalculateValue(float initialValue, StatInfluenceValueTarget valueTarget)
        {
            float modifier = 0f;
            float multiplier = 1f;
            foreach (StatInfluenceInstance influence in _influences.Values)
            {
                if (influence.ValueTarget != valueTarget)
                    continue;

                if (influence.Type == StatInfluenceType.Modifier)
                    modifier += influence.Amount;
                else
                    multiplier += influence.Amount;
            }

            return (initialValue + modifier) * multiplier;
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

        public void ClearModifiers(StatInfluenceValueTarget? valueTarget = null)
        {
            ClearInfluencesOfType(valueTarget ?? defaultValueTarget, StatInfluenceType.Modifier);
        }

        public void ClearMultipliers(StatInfluenceValueTarget? valueTarget = null)
        {
            ClearInfluencesOfType(valueTarget ?? defaultValueTarget, StatInfluenceType.Multiplier);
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
