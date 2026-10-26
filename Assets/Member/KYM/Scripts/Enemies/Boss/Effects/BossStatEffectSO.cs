using Member.PJM.Scripts.Actor.Stat;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss.Effects
{
    [CreateAssetMenu(fileName = "Boss stat effect", menuName = "KymSO/Boss/Effects/Stat")]
    public class BossStatEffectSO : BossPhaseEffectSO
    {
        [SerializeField] private ActorSubStatSO stat;
        [SerializeField] private float additive;
        [Tooltip("배율 1.3은 30% 증가로 적용한다.")]
        [SerializeField, Min(1f)] private float multiplier = 1f;

        public override BossPhaseEffect CreateEffect(AbstractEnemy owner)
        {
            ActorSubStatSO runtimeStat = owner.GetModule<IActorStatModule>().GetSubStat(stat);
            return new StatEffect(runtimeStat, additive, multiplier);
        }

        private sealed class StatEffect : BossPhaseEffect
        {
            private readonly ActorSubStatSO _stat;
            private readonly float _additive;
            private readonly float _multiplier;
            private readonly StatInfluenceCollection _influences = new();

            public StatEffect(ActorSubStatSO stat, float additive, float multiplier)
            {
                _stat = stat;
                _additive = additive;
                _multiplier = multiplier;
            }

            public override void Enter()
            {
                _influences.Add(_stat.AddInfluence(StatInfluenceType.Add, _additive, StatInfluenceValueTarget.CurrentValue));
                // Actor 스탯은 0.3을 30% 증가로 해석한다.
                _influences.Add(_stat.AddInfluence(StatInfluenceType.Multiply, _multiplier - 1f, StatInfluenceValueTarget.CurrentValue));
            }

            public override void Dispose() => _influences.Clear();
        }
    }
}
