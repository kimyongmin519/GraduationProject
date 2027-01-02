using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class EnemyRollOutSkill : AbstractEnemySkill
    {
        [SerializeField] private AnimParamSO rollAnimParam;
        [SerializeField] private float crossFadeDuration = 0.15f;

        private AgentTrigger _trigger;
        private NavAgentRenderer _navRenderer;
        private bool _previousRotation;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            _navRenderer = _ownerEnemy.GetModule<NavAgentRenderer>();
        }


        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null || NormalizedCooldown < 1f) return false;

            Vector3 distanceToTarget = target.transform.position - _ownerEnemy.transform.position;
            distanceToTarget.y = 0f;

            return distanceToTarget.sqrMagnitude <= SkillData.skillRange * SkillData.skillRange;
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _ownerEnemy.AddStatus(AgentStatus.Invincible);

            _previousRotation = _navRenderer.UpdateRotationByAnimator;
            _navRenderer.UpdateRotationByAnimator = true;

            Vector3 direction = _ownerEnemy.transform.position - target.transform.position;
            direction.y = 0f;
            _ownerEnemy.transform.forward = direction.sqrMagnitude > 0.0001f
                ? direction.normalized : -_ownerEnemy.transform.forward;

            _renderer.PlayClip(rollAnimParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0);
            _trigger.OnAnimationEnd += StopSkill;
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _trigger.OnAnimationEnd -= StopSkill;

            _ownerEnemy.RemoveStatus(AgentStatus.Invincible);
            _navRenderer.UpdateRotationByAnimator = _previousRotation;
            base.StopSkill();
        }

        private void OnDisable() => StopSkill();
    }
}
