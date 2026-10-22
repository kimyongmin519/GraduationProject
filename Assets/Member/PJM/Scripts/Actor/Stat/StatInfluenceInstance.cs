using System;

namespace Member.PJM.Scripts.Actor.Stat
{
    public interface IStatInfluenceTarget
    {
        StatInfluenceValueTarget DefaultValueTarget { get; }
        void SetInfluence(StatInfluenceInstance influence, float amount);
        void RemoveInfluence(StatInfluenceInstance influence);
    }
    
    public enum StatInfluenceType
    {
        Modifier,
        Multiplier
    }

    public enum StatInfluenceValueTarget
    {
        MaxValue,
        CurrentValue
    }

    /// <summary>효과 하나의 ID, 대상, 수치와 적용 수명을 보관합니다.</summary>
    public sealed class StatInfluenceInstance : IDisposable
    {
        public Guid Id { get; } = Guid.NewGuid();
        public IStatInfluenceTarget Target { get; }
        public StatInfluenceType Type { get; }
        public StatInfluenceValueTarget ValueTarget { get; }
        public float Amount { get; private set; }
        public bool IsApplied { get; private set; }

        public StatInfluenceInstance(IStatInfluenceTarget target, StatInfluenceType type, float amount,
            StatInfluenceValueTarget? valueTarget = null)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));
            if (type != StatInfluenceType.Modifier && type != StatInfluenceType.Multiplier)
                throw new ArgumentOutOfRangeException(nameof(type));
            StatInfluenceValueTarget resolvedTarget = valueTarget ?? target.DefaultValueTarget;
            if (resolvedTarget != StatInfluenceValueTarget.MaxValue && resolvedTarget != StatInfluenceValueTarget.CurrentValue)
                throw new ArgumentOutOfRangeException(nameof(valueTarget));

            Target = target;
            Type = type;
            ValueTarget = resolvedTarget;
            SetAmount(amount);
        }

        public void SetAmount(float amount)
        {
            if (float.IsNaN(amount) || float.IsInfinity(amount) ||
                (Type == StatInfluenceType.Multiplier && amount < 0f))
                throw new ArgumentOutOfRangeException(nameof(amount));

            Target.SetInfluence(this, amount);
        }

        internal void CommitAmount(float amount)
        {
            Amount = amount;
            IsApplied = true;
        }

        internal void MarkRemoved() => IsApplied = false;

        public void Remove()
        {
            if (!IsApplied)
                return;

            if (!(Target is UnityEngine.Object unityTarget) || unityTarget != null)
                Target.RemoveInfluence(this);

            IsApplied = false;
        }

        public void Dispose() => Remove();

    }
}
