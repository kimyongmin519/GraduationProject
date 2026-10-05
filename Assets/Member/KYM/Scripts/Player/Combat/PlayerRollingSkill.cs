using System.Collections;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerRollingSkill : AbstractPlayerSkill
    {
        [SerializeField] private AnimParamSO rollingParam;
        [SerializeField] private AnimationCurve rollingCurve;
        [SerializeField] private float speed = 4f;
        [SerializeField] private float rollingDuration = 0.4f;
        [SerializeField] private AssetNameSO rollingVfx;


        private AgentTrigger _trigger;
        private VfxModule _vfxModule;
        
        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _player.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, "애니메이션 트리거가 있어야 rolling 스킬이 정상작동합니다.");
            _vfxModule = _player.GetModule<VfxModule>();
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return NormalizedCooldown >= 1f && !IsUsing;
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            if (rollingVfx != null)
            {
                _vfxModule?.PlayVfx(rollingVfx.AssetHash);
            }
            
            Vector3 worldMousePosition = _player.PlayerInput.GetWorldMousePosition();
            Vector3 direction = (worldMousePosition - _player.transform.position).normalized;
            _movement.RotateTo(direction);
            StartCoroutine(RollingCoroutine());
        }

        private IEnumerator RollingCoroutine()
        {
            _renderer.PlayClip(rollingParam.ParamHash, 0f, 0.01f);
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _movement.CanManualMove = false;
            float currentDuration = 0f;
            Vector3 forward = _player.transform.forward;
            while (IsUsing)
            {
                float percent =  currentDuration / rollingDuration;
                currentDuration += Time.fixedDeltaTime;
                float force = rollingCurve.Evaluate(percent) * speed;
                _movement.SetMovementVelocity(forward * force);
                yield return new WaitForFixedUpdate();
            }
            
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            _movement.CanManualMove = true;
        }

        private void HandleAnimationEnd() => StopSkill();

    }
}