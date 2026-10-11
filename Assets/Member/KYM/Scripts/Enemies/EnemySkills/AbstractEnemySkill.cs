using System;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public abstract class AbstractEnemySkill : MonoBehaviour, ISkill, ICooldownRecovery
    {
        public event Action OnSkillEnd;
        [field: SerializeField] public SkillDataSO SkillData { get; private set; }

        protected AbstractEnemy _ownerEnemy;
        protected float _lastUseTime;
        protected IRenderer _renderer;
        public bool IsUsing { get; private set; }
        private float _cooldownProgress;
        private float _lastCooldownUpdateTime;
        private float _cooldownRecoverySpeed = 1f;

        public float NormalizedCooldown
        {
            get
            {
                UpdateCooldown();
                return _cooldownProgress;
            }
        }

        public virtual void InitializeSkill(ISkillModule skillModule)
        {
            _ownerEnemy = skillModule.Owner as AbstractEnemy;
            Debug.Assert(_ownerEnemy != null, $"적 스킬은 반드시 적 공격콤포넌트 밑에 있어야 합니다. {gameObject}");
            _renderer = _ownerEnemy.GetModule<IRenderer>();
            _cooldownRecoverySpeed = 1f;
            _lastCooldownUpdateTime = Time.time;
            // 기존의 게임 시작 시점 기준 초기 쿨다운을 유지한다.
            _cooldownProgress = SkillData.cooldown <= 0f ? 1f
                : Mathf.Clamp01((Time.time - _lastUseTime) / SkillData.cooldown);
        }

        public void SetCooldownRecoverySpeed(float speed)
        {
            if (float.IsNaN(speed) || float.IsInfinity(speed)) return;
            // 변경 전까지의 경과 시간은 이전 회복 속도로 반영한다.
            UpdateCooldown();
            _cooldownRecoverySpeed = Mathf.Max(0.01f, speed);
        }

        private void UpdateCooldown()
        {
            float currentTime = Time.time;
            float elapsed = Mathf.Max(0f, currentTime - _lastCooldownUpdateTime);
            _lastCooldownUpdateTime = currentTime;
            _cooldownProgress = SkillData.cooldown <= 0f ? 1f
                : Mathf.Clamp01(_cooldownProgress + elapsed * _cooldownRecoverySpeed / SkillData.cooldown);
        }

        public abstract bool CanUseSkill(GameObject target = null);

        public virtual void UseSkill(GameObject target = null)
        {
            IsUsing = true;
        }

        public virtual void StopSkill()
        {
            IsUsing = false;
            _lastUseTime = Time.time;
            _cooldownProgress = SkillData.cooldown <= 0f ? 1f : 0f;
            _lastCooldownUpdateTime = _lastUseTime;
            OnSkillEnd?.Invoke();
        }
    }
}
