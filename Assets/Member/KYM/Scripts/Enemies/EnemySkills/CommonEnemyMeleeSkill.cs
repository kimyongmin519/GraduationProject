using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.StatSystem;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using TMPro;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    public class CommonEnemyMeleeSkill : AbstractEnemySkill
    {
        [SerializeField] private AnimParamSO attackAnimParam;
        [SerializeField] private float crossFadeDuration = 0.15f;

        [Header("회전 설정")]
        [Tooltip("(공격 애니메이션에 Lock 이벤트를 쏠 때까지 돈다.)")]
        [SerializeField] private bool isRotationAttack;
        [Min(0.1f)] [SerializeField] private float rotateSpeed = 10f;
        
        private AgentTrigger _trigger;
        private ISmoothRotateMover _smoothRotate;
        private AbstractDamageCaster _damageCaster;
        private IStatModule _statModule;

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, $"애니메이션 트리거가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
            _damageCaster = GetComponentInChildren<AbstractDamageCaster>();
            Debug.Assert(_damageCaster != null, "CommonEnemyMeleeSkill은 데미지 캐스터를 필요로 합니다!");
            _statModule = _ownerEnemy.GetModule<IStatModule>();
            Debug.Assert(_statModule != null, "CommonEnemyMeleeSkill은 스탯 모듈을 필요로 합니다!");
                
            if (isRotationAttack)
            {
                _smoothRotate = _ownerEnemy.GetModule<ISmoothRotateMover>();
                Debug.Assert(_trigger != null, $"쓰무스로에티트무버가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
            }
            
            _damageCaster.InitCaster(_ownerEnemy);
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
            _trigger.OnFacingLocked += StopRotate;
            _trigger.OnDamageCast += HandleDamageCast;
            
            _smoothRotate.BeginSmoothRotate(target.transform, rotateSpeed, 999); //어차피 이벤트로 회전이 멈추기 때문에 걍 999
            
            _renderer.PlayClip(attackAnimParam.ParamHash, 0, crossFadeDuration);
        }

        private void HandleDamageCast()
        {
            DamageData damage = _statModule.CalculateDamage(SkillData);

            _damageCaster.CastDamage(_damageCaster.transform.position,
                _ownerEnemy.transform.forward, damage);
        }

        private void StopRotate()
        {
            _trigger.OnFacingLocked -= StopRotate;
            _smoothRotate.CancelSmoothRotate();
        }

        public override void StopSkill()
        {
            base.StopSkill();
            _trigger.OnAnimationEnd -= StopSkill;
            _trigger.OnFacingLocked -= StopRotate;
            _trigger.OnDamageCast -= HandleDamageCast;
        }
    }
}