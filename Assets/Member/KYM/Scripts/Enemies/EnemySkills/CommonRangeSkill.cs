using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonRangeSkill : AbstractEnemySkill
    {
        [SerializeField] private AnimParamSO attackAnimParam;
        [SerializeField] private float crossFadeDuration = 0.15f;

        private AgentTrigger _trigger;
        private AgentSensor _sensor;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            _sensor = _ownerEnemy.GetModule<AgentSensor>();
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null) return false;

            Vector3 distance = target.transform.position - _ownerEnemy.transform.position;
            distance.y = 0;

            return NormalizedCooldown >= 1f
                   && distance.magnitude <= SkillData.skillRange
                   && _sensor.IsTargetIsInSight(target.transform);
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _renderer.PlayClip(attackAnimParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0);
            _trigger.OnAnimationEnd += StopSkill;
        }

        public override void StopSkill()
        {
            base.StopSkill();
            _trigger.OnAnimationEnd -= StopSkill;
        }
    }
}
