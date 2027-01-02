using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class EnemyBackWalkSkill : AbstractEnemySkill
    {
        [Tooltip("지정하면 우선 스킬의 사거리 안에서 해당 스킬이 쿨타임일 때만 뒷걸음칩니다. 비워두면 자체 사거리를 사용합니다.")]
        [SerializeField] private AbstractEnemySkill prioritySkill;
        [SerializeField] private AnimParamSO backWalkParam;
        [SerializeField] private AnimParamSO idleParam;
        [SerializeField, Min(0f)] private float crossFadeDuration = 0.12f;
        [SerializeField, Min(0f)] private float clearance = 0.5f;

        private INavMovement _movement;
        private Transform _target;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _movement = _ownerEnemy.GetModule<INavMovement>();
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return target != null && !IsUsing && NormalizedCooldown >= 1f
                   && CanRetreat(target.transform, out _);
        }

        private bool CanRetreat(Transform target, out Vector3 facing)
        {
            Transform self = _ownerEnemy.transform;
            Vector3 offset = target.position - self.position;
            offset.y = 0f;
            facing = offset.sqrMagnitude > 0.0001f ? offset.normalized : self.forward;

            float range = prioritySkill != null ? prioritySkill.SkillData.skillRange : SkillData.skillRange;
            if (offset.sqrMagnitude > range * range) return false;
            if (prioritySkill != null && prioritySkill.NormalizedCooldown >= 1f) return false;

            return !NavMesh.Raycast(self.position, self.position - facing * clearance,
                out _, _movement.NavAgent.areaMask);
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _target = target.transform;
            _renderer.PlayClip(backWalkParam.ParamHash, crossFadeDuration, 0f);
        }

        private void Update()
        {
            if (!IsUsing) return;
            if (_target == null || _ownerEnemy.IsDead || !CanRetreat(_target, out Vector3 facing))
            {
                StopSkill();
                return;
            }

            _ownerEnemy.transform.forward = facing;
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _target = null;
            // 반복 클립의 루트 모션을 종료한 뒤 BT에 스킬 종료를 알린다.
            if (!_ownerEnemy.IsDead && !_ownerEnemy.IsStaggered && _renderer.Animator.isActiveAndEnabled)
                _renderer.PlayClip(idleParam.ParamHash, crossFadeDuration, 0f);

            base.StopSkill();
        }

        private void OnDisable() => StopSkill();
    }
}
