using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonEnemyRunAttackSkill : AbstractEnemySkill
    {
        [SerializeField] private AnimParamSO attackAnimParam;
        [SerializeField] private float crossFadeDuration = 0.15f;

        [Header("회전")]
        [Tooltip("타깃 방향을 계속 추적하는 시간(초)이다. 0이면 시작 방향을 유지한다.")]
        [Min(0f)] [SerializeField] private float rotateDuration = 0.5f;
        [Tooltip("타깃 방향으로 회전하는 보간 속도이다.")]
        [Min(0.1f)] [SerializeField] private float rotateSpeed = 10f;

        private ISmoothRotateMover _smoothMover;
        private AgentTrigger _trigger;

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, $"애니메이션 트리거가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
            _smoothMover = _ownerEnemy.GetModule<ISmoothRotateMover>();
            Debug.Assert(_smoothMover != null, "CommonEnemyRunAttackSkill은 ISmoothRotateMover가 필요합니다!");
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
            _smoothMover.BeginSmoothRotate(target.transform, rotateSpeed, rotateDuration);
            _trigger.OnAnimationEnd += StopSkill;
            _renderer.PlayClip(attackAnimParam.ParamHash, 0, crossFadeDuration);
        }

        public override void StopSkill()
        {
            _trigger.OnAnimationEnd -= StopSkill;
            _smoothMover.CancelSmoothRotate();
            base.StopSkill();
        }

        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }
    }
}
