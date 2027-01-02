using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Enemies.Navigation;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonRangeSkill : AbstractEnemySkill
    {
        [SerializeField] private AnimParamSO attackAnimParam;
        [SerializeField] private float crossFadeDuration = 0.15f;
        [SerializeField] private EnemyProjectile projectile;
        [SerializeField] private Transform launchPoint;
        [SerializeField] private float aimHeight = 1f;
        [Tooltip("지정하면 해당 스킬의 사거리 안에서는 사격을 시작하지 않고 준비 중인 사격도 취소합니다.")]
        [SerializeField] private SkillDataSO closeRangeSkill;

        private AgentTrigger _trigger;
        private AgentSensor _sensor;
        private DamageCalculateModule _damage;
        private ISmoothRotateMover _rotation;
        private RangeEnemyDataSO _range;
        private Transform _target;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            _sensor = _ownerEnemy.GetModule<AgentSensor>();
            _damage = _ownerEnemy.GetModule<DamageCalculateModule>();
            _rotation = _ownerEnemy.GetModule<ISmoothRotateMover>();
            _range = (_ownerEnemy as IHasRangeData)?.RangeData;
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            if (target == null) return false;

            Vector3 offset = target.transform.position - _ownerEnemy.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;

            bool tooClose = closeRangeSkill != null
                ? distance <= closeRangeSkill.skillRange
                : _range != null && distance < _range.MinRange;

            return !tooClose && NormalizedCooldown >= 1f
                   && distance <= SkillData.skillRange
                   && !_sensor.HasObstacle(offset.normalized, distance);
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            _target = target.transform;
            _rotation.BeginSmoothRotate(_target, 12f, float.PositiveInfinity);
            _trigger.OnDamageCast += Release;
            _renderer.PlayClip(attackAnimParam.ParamHash, crossFadeDuration: crossFadeDuration, normalizedTime: 0);
            _trigger.OnAnimationEnd += StopSkill;
        }

        private void Update()
        {
            if (!IsUsing || _target == null || (closeRangeSkill == null && _range == null)) return;

            // 당기는 도중에도 근접하면 발사를 취소하고 BT가 회피를 선택하도록 한다.
            Vector3 offset = _target.position - _ownerEnemy.transform.position;
            offset.y = 0f;
            float cancelDistance = closeRangeSkill != null ? closeRangeSkill.skillRange : _range.RunOutDistance;
            if (offset.sqrMagnitude <= cancelDistance * cancelDistance)
                StopSkill();
        }

        private void Release()
        {
            if (_target == null) return;

            Vector3 origin = launchPoint.position;
            Vector3 direction = _target.position + Vector3.up * aimHeight - origin;
            _target = null;
            _rotation.CancelSmoothRotate();
            EnemyProjectile shot = Instantiate(projectile, origin, Quaternion.LookRotation(direction),
                new InstantiateParameters { scene = gameObject.scene });
            shot.Launch(_damage.CreateDamage(SkillData, direction));
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _target = null;
            _rotation.CancelSmoothRotate();
            _trigger.OnDamageCast -= Release;
            _trigger.OnAnimationEnd -= StopSkill;
            base.StopSkill();
        }

        private void OnDisable() => StopSkill();
    }
}
