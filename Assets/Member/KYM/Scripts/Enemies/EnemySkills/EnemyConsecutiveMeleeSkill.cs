using System;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    [Serializable]
    public class ConsecutiveAttackStep
    {
        public AnimParamSO animationParam;
        [Tooltip("해당 타격의 데미지·공격 강도·방향입니다. ID·쿨다운·시작 거리는 전체 스킬 데이터를 사용합니다.")]
        public SkillDataSO skillData;
    }

    public class EnemyConsecutiveMeleeSkill : CommonEnemyMeleeSkill
    {
        [SerializeField] private ConsecutiveAttackStep[] attackSteps;
        private int _attackIndex;

        protected override SkillDataSO CurrentAttackData => attackSteps[_attackIndex].skillData;

        protected override bool HasValidAttacks()
        {
            if (attackSteps == null || attackSteps.Length == 0) return false;
            foreach (ConsecutiveAttackStep step in attackSteps)
                if (step == null || step.animationParam == null || step.skillData == null) return false;
            return true;
        }

        protected override int SelectStartingAttackHash()
        {
            _attackIndex = 0;
            return attackSteps[_attackIndex].animationParam.ParamHash;
        }

        protected override void OnAttackAnimationEnded()
        {
            int nextIndex = _attackIndex + 1;
            if (nextIndex >= attackSteps.Length)
            {
                StopSkill();
                return;
            }

            int previousHash = attackSteps[_attackIndex].animationParam.ParamHash;
            _attackIndex = nextIndex;
            int nextHash = attackSteps[_attackIndex].animationParam.ParamHash;
            PlayAttackAnimation(nextHash, restart: nextHash == previousHash);
        }

        protected override bool IsCurrentAttackEvent(AnimationEvent animationEvent)
        {
            int hash = attackSteps[_attackIndex].animationParam.ParamHash;
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            return state.shortNameHash == hash || state.fullPathHash == hash;
        }
    }
}
