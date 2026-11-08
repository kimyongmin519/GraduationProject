using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class EnemyAnimationSkill : AbstractEnemySkill
    {
        [SerializeField] private AnimParamSO animParam;
        [SerializeField] private float crossFadeDuration = 0.15f;

        private AgentTrigger _trigger;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, $"애니메이션 트리거가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null)
                return false;

            Vector3 distanceToTarget = target.transform.position - _ownerEnemy.transform.position;
            distanceToTarget.y = 0;

            return NormalizedCooldown >= 1f && distanceToTarget.sqrMagnitude <= SkillData.skillRange * SkillData.skillRange;
        }
        
        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _trigger.OnAnimationEnd += StopSkill;
            _renderer.PlayClip(animParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0);
        }

        public override void StopSkill()
        {
            base.StopSkill();
            _trigger.OnAnimationEnd -= StopSkill;
        }
    }
}
