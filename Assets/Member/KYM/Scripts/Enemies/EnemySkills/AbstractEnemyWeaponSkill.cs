using Member.KYM.Scripts.CombatSystem;
using Member.PJM.Scripts.Combat;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public abstract class AbstractEnemyWeaponSkill : AbstractEnemySkill
    {
        private EnemyAttackHandler _attackHandler;
        private OverlapDamageCaster _overlapCaster;
        private DamageCalculateModule _damageCalculate;
        private AttackSoundModule _attackSoundModule;

        protected virtual SkillDataSO CurrentAttackData => SkillData;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _damageCalculate = _ownerEnemy.GetModule<DamageCalculateModule>();
            _attackSoundModule = _ownerEnemy.GetModule<AttackSoundModule>();
            _attackHandler = _ownerEnemy.GetModule<EnemyAttackHandler>();
            Debug.Assert(_damageCalculate != null, "근접 공격은 데미지 계산 모듈이 필요합니다.", this);

            // 무기 판정 모듈이 없는 기존 적만 스킬별 범위 판정을 사용한다.
            if (_attackHandler != null) return;
            _overlapCaster = GetComponentInChildren<OverlapDamageCaster>();
            Debug.Assert(_overlapCaster != null, "무기 판정 모듈 또는 범위 판정 캐스터가 필요합니다.", this);
            _overlapCaster.InitCaster(_ownerEnemy);
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            if (_attackHandler != null) _attackHandler.OnHit += HandleHit;
            else _overlapCaster.OnHit += HandleHit;
        }

        private void HandleHit(DamageDataContext damage)
        {
            if (_attackSoundModule != null)
                _attackSoundModule.PlayHitSound(CurrentAttackData.hitSound, damage.HitPoint);
        }

        protected void BeginDamageCast()
        {
            DamageDataContext damage = _damageCalculate.CreateDamage(CurrentAttackData, _ownerEnemy.transform.forward);
            if (_attackHandler != null) _attackHandler.BeginDamageCast(damage);
            else _overlapCaster.BeginDamageCast(damage);
        }

        protected void CastDamageOnce()
        {
            Vector3 direction = _ownerEnemy.transform.forward;
            DamageDataContext damage = _damageCalculate.CreateDamage(CurrentAttackData, direction);
            if (_attackHandler != null) _attackHandler.CastOnce(damage);
            else _overlapCaster.CastDamage(_overlapCaster.transform.position, direction, damage);
        }

        protected void EndDamageCast()
        {
            if (_attackHandler != null) _attackHandler.EndDamageCast();
            else _overlapCaster.EndDamageCast();
        }

        protected void CancelDamageCast()
        {
            if (_attackHandler != null) _attackHandler.ClearAttack();
            else _overlapCaster.EndDamageCast();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            CancelDamageCast();
            if (_attackHandler != null) _attackHandler.OnHit -= HandleHit;
            else _overlapCaster.OnHit -= HandleHit;
            base.StopSkill();
        }
    }
}
