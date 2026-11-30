using System;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.SoundSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class HealthModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private ActorSubStatSO healthStat;
        [field: SerializeField] public bool IsInvincible { get; set; }

        private IActorStatModule _statModule;
        private ActorSubStatSO _runtimeHealth;
        private float _lastCurrentHealth;
        private float _lastMaxHealth;
        private ModuleOwner _owner;

        private ActorSubStatSO Stat => _runtimeHealth ??= _statModule.GetSubStat(healthStat);
        public float CurrentHealth => Stat.CurrentValue;
        public float MaxHealth => Stat.MaxValue;
        public event Action OnDeath;
        public event Action<float, float> OnHealthChanged;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _statModule = owner.GetModule<IActorStatModule>();
            Debug.Assert(_statModule != null, "체력 모듈은 Actor 스탯 모듈이 필요합니다.");
        }

        public void AfterInit()
        {
            Stat.ChangeCurrentValue(MaxHealth - CurrentHealth);
            _lastCurrentHealth = CurrentHealth;
            _lastMaxHealth = MaxHealth;
            Stat.OnValueChanged += HandleHealthChanged;
            Stat.OnMaxValueChanged += HandleMaxHealthChanged;
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public void ApplyDamage(float damageAmount)
        {
            if (IsInvincible) return;
            Stat.ChangeCurrentValue(-damageAmount);
        }

        public void Kill() => Stat.ChangeCurrentValue(-CurrentHealth);

        private void HandleHealthChanged(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            PublishHealth();
        }

        private void HandleMaxHealthChanged(ActorSubStatSO stat, float maxValue, float prevMaxValue)
        {
            // 최대치 감소로 현재값이 이미 제한됐을 수 있으므로 마지막 알림 값을 사용한다.
            float ratio = prevMaxValue > 0f ? _lastCurrentHealth / prevMaxValue : 0f;
            Stat.ChangeCurrentValue(maxValue * ratio - CurrentHealth);
            PublishHealth();
        }

        private void PublishHealth()
        {
            float current = CurrentHealth;
            float max = MaxHealth;
            if (Mathf.Approximately(current, _lastCurrentHealth) && Mathf.Approximately(max, _lastMaxHealth)) return;

            bool died = _lastCurrentHealth > 0f && current <= 0f;
            _lastCurrentHealth = current;
            _lastMaxHealth = max;
            OnHealthChanged?.Invoke(current, max);
            if (died) OnDeath?.Invoke();
        }

        private void OnDestroy()
        {
            if (_runtimeHealth == null) return;
            _runtimeHealth.OnValueChanged -= HandleHealthChanged;
            _runtimeHealth.OnMaxValueChanged -= HandleMaxHealthChanged;
        }
    }
}
