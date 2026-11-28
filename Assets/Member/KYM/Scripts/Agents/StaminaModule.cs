using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class StaminaModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private ActorSubStatSO staminaStat;
        [SerializeField, Min(0f)] private float staminaRegainAmount = 1f;
        [Tooltip("회복이 시작된 뒤 한 번 회복할 때마다 인터벌")]
        [SerializeField, Min(0.01f)] private float staminaRegainInterval = 0.5f;
        [Tooltip("마지막 스태미나 소모 후 첫 회복까지 기다리는 시간")]
        [SerializeField, Min(0f)] private float staminaRegainDelay;

        private IActorStatModule _statModule;
        private ActorSubStatSO _runtimeStamina;
        private AbstractSkillModule _skillModule;
        private float _regainTimer;
        private float _lastCurrentStamina;
        private float _lastMaxStamina;

        private ActorSubStatSO Stat => _runtimeStamina ??= _statModule.GetSubStat(staminaStat);
        public float CurrentStamina => Stat.CurrentValue;
        public float MaxStamina => Stat.MaxValue;
        public event Action<float, float> OnStaminaChanged;

        public void Initialize(ModuleOwner owner)
        {
            _statModule = owner.GetModule<IActorStatModule>();
            _skillModule = owner.GetModule<AbstractSkillModule>();
            _regainTimer = 0f;
            Debug.Assert(_statModule != null, "스태미나 모듈은 Actor 스탯 모듈이 필요합니다.");
            Debug.Assert(_skillModule != null, "스태미나 모듈은 스킬 모듈이 필요합니다.");
        }

        public void AfterInit()
        {
            Stat.ChangeCurrentValue(MaxStamina - CurrentStamina);
            _lastCurrentStamina = CurrentStamina;
            _lastMaxStamina = MaxStamina;
            Stat.OnValueChanged += HandleStaminaChanged;
            Stat.OnMaxValueChanged += HandleMaxStaminaChanged;
            OnStaminaChanged?.Invoke(CurrentStamina, MaxStamina);
        }

        public bool CanUseStamina(float amount)
        {
            return amount >= 0f && (amount == 0f || CurrentStamina > 0f);
        }

        public bool TryUseStamina(float amount)
        {
            if (!CanUseStamina(amount)) return false;
            if (amount == 0f) return true;

            _regainTimer = staminaRegainDelay;
            Stat.ChangeCurrentValue(-amount);
            return true;
        }

        public void EnsureMinimum(float amount)
        {
            float minimum = Mathf.Clamp(amount, 0f, MaxStamina);
            if (CurrentStamina < minimum)
                Stat.ChangeCurrentValue(minimum - CurrentStamina);
        }

        private void Update()
        {
            if (CurrentStamina >= MaxStamina || _skillModule.IsUsingSkill) return;

            _regainTimer -= Time.deltaTime;
            if (_regainTimer > 0f) return;

            // 회복 간격의 남은 시간을 다음 프레임에 반영한다.
            int regainCount = Mathf.FloorToInt(-_regainTimer / staminaRegainInterval) + 1;
            _regainTimer += regainCount * staminaRegainInterval;
            Stat.ChangeCurrentValue(staminaRegainAmount * regainCount);
        }

        private void HandleStaminaChanged(ActorSubStatSO stat, float currentValue, float prevValue)
        {
            PublishStamina();
        }

        private void HandleMaxStaminaChanged(ActorSubStatSO stat, float maxValue, float prevMaxValue)
        {
            float ratio = prevMaxValue > 0f ? _lastCurrentStamina / prevMaxValue : 0f;
            Stat.ChangeCurrentValue(maxValue * ratio - CurrentStamina);
            PublishStamina();
        }

        private void PublishStamina()
        {
            float current = CurrentStamina;
            float max = MaxStamina;
            if (Mathf.Approximately(current, _lastCurrentStamina) && Mathf.Approximately(max, _lastMaxStamina)) return;

            _lastCurrentStamina = current;
            _lastMaxStamina = max;
            OnStaminaChanged?.Invoke(current, max);
        }

        private void OnDestroy()
        {
            if (_runtimeStamina == null) return;
            _runtimeStamina.OnValueChanged -= HandleStaminaChanged;
            _runtimeStamina.OnMaxValueChanged -= HandleMaxStaminaChanged;
        }
    }
}
