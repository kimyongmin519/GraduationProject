using System;
using System.Collections.Generic;

namespace Member.PJM.Scripts.Actor.Stat
{
    /// <summary>레벨 또는 버프 소유자가 자신에게 속한 효과들을 보관하고 해제합니다.</summary>
    public sealed class StatInfluenceCollection : IDisposable
    {
        private readonly List<StatInfluenceInstance> _influences = new();
        public IReadOnlyList<StatInfluenceInstance> Influences => _influences.AsReadOnly();

        public StatInfluenceInstance Add(StatInfluenceInstance influence)
        {
            _influences.Add(influence);
            return influence;
        }

        public bool TryUpdateInfluence(Guid id, float amount)
        {
            foreach (StatInfluenceInstance influence in _influences)
            {
                if (influence.Id != id)
                    continue;

                influence.SetAmount(amount);
                return true;
            }

            return false;
        }

        public bool TryUpdateInfluence(StatInfluenceInstance influence, float amount)
        {
            if (!_influences.Contains(influence))
                return false;

            influence.SetAmount(amount);
            return true;
        }

        public void Remove(StatInfluenceInstance influence)
        {
            if (_influences.Remove(influence))
                influence.Remove();
        }

        public void Clear()
        {
            foreach (StatInfluenceInstance influence in _influences)
                influence.Remove();

            _influences.Clear();
        }

        public void Dispose() => Clear();
    }
}
