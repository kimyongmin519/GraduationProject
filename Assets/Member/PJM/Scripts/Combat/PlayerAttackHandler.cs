using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Combat
{
    [DisallowMultipleComponent]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.Demo", null, null)]
    public sealed class PlayerAttackHandler : WeaponAttackHandler
    {
        public override void ClearAttack()
        {
            // 마지막 궤적은 환경 충돌 연출에만 사용한다.
            ResetDamage();
            if (HitDetector != null)
                HitDetector.EndAttack();
        }

        protected override bool ApplyHit(IDamageable target, ref DamageDataContext damage)
        {
            // 플레이어는 피해가 거부된 접촉에도 기존 타격 연출을 유지한다.
            target.ApplyDamage(damage);
            return true;
        }
    }
}
