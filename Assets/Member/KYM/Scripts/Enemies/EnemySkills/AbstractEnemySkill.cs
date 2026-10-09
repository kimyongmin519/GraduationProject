using System;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public abstract class AbstractEnemySkill : MonoBehaviour, ISkill
    {
        public event Action OnSkillEnd;
        [field: SerializeField] public SkillDataSO SkillData { get; private set; }

        protected AbstractEnemy _ownerEnemy;
        protected float _lastUseTime;
        protected IRenderer _renderer;
        public bool IsUsing { get; private set; }
        public float NormalizedCooldown => Mathf.Approximately(SkillData.cooldown, 0)
            ? 1f
            : Mathf.Clamp01( (Time.time - _lastUseTime) / SkillData.cooldown);

        public virtual void InitializeSkill(ISkillModule skillModule)
        {
            _ownerEnemy = skillModule.Owner as AbstractEnemy;
            Debug.Assert(_ownerEnemy != null, $"적 스킬은 반드시 적 공격콤포넌트 밑에 있어야 합니다. {gameObject}");
            _renderer = _ownerEnemy.GetModule<IRenderer>();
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
            OnSkillEnd?.Invoke();
        }
    }
}