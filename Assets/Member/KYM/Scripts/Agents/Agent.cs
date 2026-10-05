using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine.Events;

namespace Member.KYM.Scripts.Agents
{
    public abstract class Agent : ModuleOwner, IDamageable
    {
        public bool IsDead { get; protected set; }
        public UnityEvent OnHit;
        public UnityEvent OnDeath;
        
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

        private void HandleDeath()
        {
            IsDead = true;
            OnDeath?.Invoke();
        }

        public void ApplyDamage(DamageData damageData)
        {
            if(IsDead) return;

            if (ActionData != null)
            {
                ActionData.HitPoint = damageData.HitPoint;
                ActionData.HitNormal = damageData.HitNormal; 
                ActionData.Attacker = damageData.Attacker;
            }
            
            OnHit?.Invoke();

            if (Health != null)
            {
                Health.ApplyDamage(damageData.DamageAmount);
            }
        }
    }
}