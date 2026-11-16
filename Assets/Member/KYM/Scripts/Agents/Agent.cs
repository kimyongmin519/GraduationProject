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
        public event System.Action<DamageData> OnDamageReceived;
        public bool CanApplyHitReaction => !IsDead && CanReactToHit;
        
        public HealthModule Health { get; private set; }
        public ActionDataModule ActionData { get; private set; }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            Health = GetModule<HealthModule>();
            ActionData = GetModule<ActionDataModule>();
        }

        protected override void AfterInitializeModules()
        {
            base.AfterInitializeModules();
            Health.OnDeath += HandleDeath;
            OnHit.AddListener(HandleHitEvent);
        }

        protected virtual void OnDestroy()
        {
            Health.OnDeath -= HandleDeath;   
            OnHit.RemoveListener(HandleHitEvent);
        }

        protected abstract void HandleHitEvent();
        protected virtual bool CanReceiveDamage => true;
        protected virtual bool CanReactToHit => true;

        protected virtual void HandleDeath()
        {
            IsDead = true;
            OnDeath?.Invoke();
        }

        public void ApplyDamage(DamageData damageData)
        {
            
            if(IsDead) return;
            if (!CanReceiveDamage) return;
            if (HasStatus(AgentStatus.Invincible) || HasStatus(AgentStatus.Climbing) || Health.IsInvincible) return;

            if (ActionData != null)
            {
                ActionData.HitPoint = damageData.HitPoint;
                ActionData.HitNormal = damageData.HitNormal; 
                ActionData.Attacker = damageData.Attacker;
            }
            
            Health.ApplyDamage(damageData.DamageAmount);
            Debug.Log($"{gameObject.name}한테 <color=red>{damageData.DamageAmount}</color> 데미지 입힘!!");

            // 치명적인 데미지도 전달하며, 피격 반응 여부는 구독자가 판단한다.
            OnDamageReceived?.Invoke(damageData);
            if (CanApplyHitReaction) OnHit?.Invoke();
        }
    }
}
