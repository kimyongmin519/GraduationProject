using System.Collections;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerRollingSkill : AbstractPlayerSkill
    {
        [SerializeField] private AnimParamSO rollingParam;
        
        [Header("이펙트 관련")]
        [SerializeField] private AssetNameSO rollingVfx;
        [SerializeField] private float effectDuration;
        
        [Header("무적 판정")]
        [SerializeField] private bool useInvincible = true;
        [SerializeField] private float invincibilityDuration;
        [Header("구르기 콜라이더")]
        [FormerlySerializedAs("invincibleColliderHeightRatio")]
        [SerializeField, Range(0.1f, 1f)] private float colliderHeightRatio = 0.5f;
        [SerializeField, Min(0f)] private float colliderShrinkDuration = 0.3f;
        
        [Header("임시")]
        [SerializeField] private float staminaAmount;
        public float StaminaCost => staminaAmount;

        private AgentTrigger _trigger;
        private VfxModule _vfxModule;
        private HealthModule _healthModule;
        private PlayerMover _mover;
        private Coroutine _invincibilityRoutine;
        private Coroutine _colliderRoutine;
        
        public override void InitializeSkill(AbstractSkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _player.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, "애니메이션 트리거가 있어야 rolling 스킬이 정상작동합니다.");
            _vfxModule = _player.GetModule<VfxModule>();
            Debug.Assert(_renderer is PlayerRenderer, "플레이어 구르기는 PlayerRenderer가 필요합니다.");
            _healthModule = _player.GetModule<HealthModule>();
            _mover = _player.GetModule<PlayerMover>();
            Debug.Assert( _healthModule != null, "플레이어 구르기는 healthModule를 필요로 합니다!");
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return NormalizedCooldown >= 1f && !IsUsing
                && _player.StaminaModule.CanUseStamina(staminaAmount);
        }

        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target) || !_player.StaminaModule.TryUseStamina(staminaAmount)) return;

            base.UseSkill(target);
            
            ActiveInvincible();
            ShrinkCollider();
            Vector3 direction = _movement.WorldMovementDirection;
            _movement.RotateTo(direction);
            ShowRollingVfx();
            Rolling();
        }

        private void Rolling()
        {
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _movement.CanManualMove = false;
            _movement.SetMovementVelocity(Vector3.zero);
            _renderer.PlayClip(rollingParam.ParamHash, crossFadeDuration: 0.02f, normalizedTime: 0f);
            
        }

        private async void ShowRollingVfx()
        {
            if (rollingVfx == null) return;
            
            _vfxModule.PlayVfx(rollingVfx.AssetHash);
            await Awaitable.WaitForSecondsAsync(effectDuration);
            _vfxModule.StopVfx(rollingVfx.AssetHash);
        }

        private void ActiveInvincible()
        {
            if (!useInvincible) return;
            
            _healthModule.IsInvincible = true;
            _invincibilityRoutine = StartCoroutine(WaitForInvincibilityEnd());
        }

        private void ShrinkCollider()
        {
            if (colliderShrinkDuration <= 0f) return;

            _mover.SetColliderHeightRatio(colliderHeightRatio);
            _colliderRoutine = StartCoroutine(WaitForColliderRestore());
        }

        private IEnumerator WaitForColliderRestore()
        {
            yield return new WaitForSeconds(colliderShrinkDuration);
            _colliderRoutine = null;
            _mover.RestoreColliderSize();
        }

        private IEnumerator WaitForInvincibilityEnd()
        {
            yield return new WaitForSeconds(invincibilityDuration);
            _invincibilityRoutine = null;
            RestoreInvincibility();
        }

        private void RestoreInvincibility()
        {
            _healthModule.IsInvincible = false;
            if (rollingVfx != null)
                _vfxModule.StopVfx(rollingVfx.AssetHash);
        }

        private void HandleAnimationEnd()
        {
            StopSkill();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            if (_invincibilityRoutine != null)
            {
                StopCoroutine(_invincibilityRoutine);
                _invincibilityRoutine = null;
                RestoreInvincibility();
            }
            if (_colliderRoutine != null)
            {
                StopCoroutine(_colliderRoutine);
                _colliderRoutine = null;
                _mover.RestoreColliderSize();
            }
            _movement.CanManualMove = true;
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            _movement.SetMovementVelocity(Vector3.zero);
            base.StopSkill();
        }

        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }

    }
}
