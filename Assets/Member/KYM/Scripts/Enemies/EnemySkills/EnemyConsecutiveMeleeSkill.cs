using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class EnemyConsecutiveMeleeSkill : CommonEnemyMeleeSkill
    {
        private int _attackIndex;

        protected override int SelectStartingAttackHash()
        {
            _attackIndex = 0;
            return AttackAnimParams[_attackIndex].ParamHash;
        }

        protected override void OnAttackAnimationEnded()
        {
            int nextIndex = _attackIndex + 1;
            if (nextIndex >= AttackAnimParams.Count)
            {
                StopSkill();
                return;
            }

            int previousHash = AttackAnimParams[_attackIndex].ParamHash;
            _attackIndex = nextIndex;
            int nextHash = AttackAnimParams[_attackIndex].ParamHash;
            PlayAttackAnimation(nextHash, restart: nextHash == previousHash);
        }

        protected override bool IsCurrentAttackEvent(AnimationEvent animationEvent)
        {
            int hash = AttackAnimParams[_attackIndex].ParamHash;
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            return state.shortNameHash == hash || state.fullPathHash == hash;
        }
    }
}
