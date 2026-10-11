using System;
using Member.KYM.Scripts.Agents.StatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss.Effects
{
    [CreateAssetMenu(fileName = "Boss stat effect", menuName = "KymSO/Boss/Effects/Stat")]
    public class BossStatEffectSO : BossPhaseEffectSO
    {
        [SerializeField] private StatSO stat;
        [SerializeField] private float additive;
        [SerializeField, Min(0f)] private float multiplier = 1f;

        public override BossPhaseEffect CreateEffect(AbstractEnemy owner)
        {
            IStatModule stats = owner.GetModule<IStatModule>();
            if (stat == null || stats == null || !stats.TryGetStat(stat.AssetIndex, out StatSO runtimeStat))
                throw new InvalidOperationException($"{name}: boss is missing the configured stat.");
            if (float.IsNaN(additive) || float.IsInfinity(additive) || multiplier < 0f
                || float.IsNaN(multiplier) || float.IsInfinity(multiplier))
                throw new InvalidOperationException($"{name}: invalid stat modifier.");
            return new StatEffect(runtimeStat, additive, multiplier);
        }

        private sealed class StatEffect : BossPhaseEffect
        {
            private readonly StatSO _stat;
            private readonly float _additive;
            private readonly float _multiplier;
            private readonly object _key = new object();

            public StatEffect(StatSO stat, float additive, float multiplier)
            {
                _stat = stat;
                _additive = additive;
                _multiplier = multiplier;
            }

            public override void Enter()
            {
                _stat.AddModifier(_key, _additive);
                _stat.AddMultiplier(_key, _multiplier);
            }

            public override void Dispose()
            {
                if (_stat == null) return;
                _stat.RemoveModifier(_key);
                _stat.RemoveMultiplier(_key);
            }
        }
    }
}
