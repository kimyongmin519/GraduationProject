using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class StunGaugeModule : MonoBehaviour, IModule, IAfterInitModule
    {
        public event Action<HitReactionType, DamageDataContext> OnHitReactionRequested;

        [SerializeField] private StunGaugeDataSO stunGaugeData;

        private Agent _agent;

        public float CurrentGauge { get; private set; }

        public void Initialize(ModuleOwner owner)
        {
            _agent = owner as Agent;
            CurrentGauge = 0f;
        }

        public void AfterInit()
        {
            _agent.OnDamageReceived += HandleDamageReceived;
        }

        private void HandleDamageReceived(DamageDataContext damage)
        {
            if (_agent.IsDead) return;

            HitReactionType reaction = AddStun(damage.AttackStrength);
            if (stunGaugeData.resetGaugeOnStun && _agent.CanApplyHitReaction
                && reaction >= HitReactionType.LightHit)
                CurrentGauge = 0f;

            OnHitReactionRequested?.Invoke(reaction, damage);
        }

        private void OnDestroy()
        {
            if (_agent == null) return;

            _agent.OnDamageReceived -= HandleDamageReceived;
        }

        private void Update()
        {
            if (_agent.IsDead) return;

            CurrentGauge = Mathf.Max(
                0f,
                CurrentGauge - stunGaugeData.decreasePerSecond * Time.deltaTime);
        }

        public HitReactionType AddStun(float attackStrength)
        {
            CurrentGauge = Mathf.Clamp(
                CurrentGauge + Mathf.Max(0f, attackStrength),
                0f,
                stunGaugeData.maxGauge);

            return GetReactionType();
        }

        private HitReactionType GetReactionType()
        {
            StunStageData[] stages = stunGaugeData.stages;

            for (int i = stages.Length - 1; i >= 0; i--)
            {
                if (CurrentGauge >= stages[i].threshold)
                    return stages[i].reactionType;
            }

            return HitReactionType.AddtiveHit;
        }
    }
}
