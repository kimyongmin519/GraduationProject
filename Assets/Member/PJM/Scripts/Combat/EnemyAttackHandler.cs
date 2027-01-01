using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Utill;
using UnityEngine;

namespace Member.PJM.Scripts.Combat
{
    public sealed class EnemyAttackHandler : WeaponAttackHandler
    {
        public void BeginDamageCast(DamageDataContext damage)
        {
            if (HasDamageData || !isActiveAndEnabled) return;
            SetDamageData(damage);
            HitDetector.BeginAttack();
        }

        public override void ClearAttack()
        {
            ResetDamage();
            if (HitDetector != null)
                HitDetector.CancelAttack();
        }

        public void EndDamageCast()
        {
            if (!HasDamageData) return;
            // 마지막 프레임까지 검사한 뒤 이번 타격의 중복 판정 기록을 지운다.
            HitDetector.EndAttack();
            ResetDamage();
        }

        public void CastOnce(DamageDataContext damage)
        {
            if (HasDamageData) return;
            BeginDamageCast(damage);
            ClearAttack();
        }

        protected override bool ApplyHit(IDamageable target, ref DamageDataContext damage)
        {
            // 피격 회전과 넉백에는 대상에서 공격자를 향하는 수평 방향이 필요하다.
            Vector3 targetPosition = ((Component)target).transform.position;
            Transform attacker = damage.Attacker.transform;
            Vector3 position = attacker.position;
            position.y = targetPosition.y;
            damage.HitNormal = ActionHelper.CalculateHitNormal(position, targetPosition, -attacker.forward);
            return target.ApplyDamage(damage);
        }
    }
}
