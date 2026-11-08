using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Enemies.EnemySkills
{
    //애니메이션만 재생해주는 도발? 느낌의 스킬, 그냥 커먼 밀리 스킬에서 데미지 캐스트를 뺀거임
    public class AnimationPlaySkill : AbstractEnemySkill
    {
        [FormerlySerializedAs("attackAnimParams")]
        [Tooltip("고정으로 할려면 1개만 넣으면 됨. 여러개 넣을 시 랜덤 재생")]
        [SerializeField] private AnimParamSO[] animParams;
        [SerializeField] private float crossFadeDuration = 0.15f;
        
        [Header("회전 설정")]
        [Tooltip("(공격 애니메이션에 Lock 이벤트를 쏠 때까지 돈다.)")]
        [SerializeField] private bool isRotationSkill;
        [Min(0.1f)] [SerializeField] private float rotateSpeed = 10f;
        
        private AgentTrigger _trigger;
        private ISmoothRotateMover _smoothRotate;

        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);

            _trigger = _ownerEnemy.GetModule<AgentTrigger>();
            if (isRotationSkill)
            {
                _smoothRotate = _ownerEnemy.GetModule<ISmoothRotateMover>();
                Debug.Assert(_trigger != null, $"쓰무스로에티트무버가 있어야 근접 공격 스킬이 정상적으로 작동합니다. {gameObject}");
            }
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
            
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _trigger.OnFacingLocked += StopRotate;
            
            if (isRotationSkill)
                _smoothRotate.BeginSmoothRotate(target.transform, rotateSpeed, 999); //어차피 이벤트로 회전이 멈추기 때문에 걍 999
            
            _renderer.PlayClip(RandAttackParamHash(), crossFadeDuration: crossFadeDuration, normalizedTime: 0);
        }
        
        private void HandleAnimationEnd()
        {
            StopSkill();
        }

        private void StopRotate()
        {
            _trigger.OnFacingLocked -= StopRotate;
            if (isRotationSkill)
                _smoothRotate.CancelSmoothRotate();
        }

        public override void StopSkill()
        {
            base.StopSkill();
            
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            _trigger.OnFacingLocked -= StopRotate;
        }
        
        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }
        
        private int RandAttackParamHash()
        {
            int hash = 0;
            int rand = Random.Range(0, animParams.Length);

            hash = animParams[rand].ParamHash;
            return hash;
        }
    }
}