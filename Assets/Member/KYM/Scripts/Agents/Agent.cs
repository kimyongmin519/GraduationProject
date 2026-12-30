using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.Agents
{
    public abstract class Agent : ModuleOwner, IDamageable
    {
        public AgentStatus Status { get; protected set; }
        public bool HasStatus(AgentStatus status) => (Status & status) == status;
        public void AddStatus(AgentStatus status) => Status |= status;
        public void RemoveStatus(AgentStatus status) => Status &= ~status;
        public bool IsDead { get; protected set; }
        public UnityEvent OnHit;
        public UnityEvent OnDeath;
        public event System.Action<DamageDataContext> OnDamageReceived;
        public bool CanApplyHitReaction => !IsDead && CanReactToHit;
        
        public HealthModule Health { get; private set; }
        public ActionDataModule ActionData { get; private set; }

        private StunGaugeModule _stunGauge;

        protected override void InitializeModules()
        {
            base.InitializeModules();
            Health = GetModule<HealthModule>();
            ActionData = GetModule<ActionDataModule>();
            _stunGauge = GetModule<StunGaugeModule>();
        }

        protected override void AfterInitializeModules()
        {
            base.AfterInitializeModules();
            Health.OnDeath += HandleDeath;
            if (_stunGauge != null)
                _stunGauge.OnHitReactionRequested += HandleHitReactionRequested;
            else
                OnHit.AddListener(HandleHitEvent);
        }

        protected virtual void OnDestroy()
        {
            Health.OnDeath -= HandleDeath;   
            if (_stunGauge != null)
                _stunGauge.OnHitReactionRequested -= HandleHitReactionRequested;
            else
                OnHit.RemoveListener(HandleHitEvent);
        }

        private void HandleHitReactionRequested(HitReactionType reaction, DamageDataContext damage)
        {
            if (!CanApplyHitReaction) return;

            ActionData.HitReaction = reaction;

            if (reaction == HitReactionType.AddtiveHit) return; //경직이 없는 피격은 별도 레이어에서 애니메이션만 재생한다.

            HandleHitEvent();
        }

        protected abstract void HandleHitEvent();
        protected virtual bool CanReceiveDamage => true;
        protected virtual bool CanReactToHit => true;

        protected virtual void HandleDeath()
        {
            IsDead = true;
            OnDeath?.Invoke();
        }

        public bool ApplyDamage(DamageDataContext damageDataContext)
        {
            
            if(IsDead) return false;
            if (!CanReceiveDamage) return false;
            if (HasStatus(AgentStatus.Invincible) || HasStatus(AgentStatus.Climbing) || Health.IsInvincible) return false;

            if (ActionData != null)
            {
                ActionData.HitPoint = damageDataContext.HitPoint;
                ActionData.HitNormal = damageDataContext.HitNormal; 
                ActionData.ImpactDirection = damageDataContext.ImpactDirection;
                ActionData.Attacker = damageDataContext.Attacker;
                ActionData.AttackRange = Mathf.Max(0f, damageDataContext.AttackRange);

                if (damageDataContext.Attacker != null)
                {
                    Vector3 offset = transform.position - damageDataContext.Attacker.transform.position;
                    offset.y = 0f;
                    ActionData.HitDistance = offset.magnitude;
                }
                else
                {
                    ActionData.HitDistance = ActionData.AttackRange;
                }
            }
            
            Health.ApplyDamage(damageDataContext.DamageAmount);
            Debug.Log($"{gameObject.name}한테 <color=red>{damageDataContext.DamageAmount}</color> 데미지 입힘!!");

            // 치명적인 데미지도 전달하며, 피격 반응 여부는 구독자가 판단한다.
            OnDamageReceived?.Invoke(damageDataContext);
            if (CanApplyHitReaction) OnHit?.Invoke();

            return true;
        }
    }
}
