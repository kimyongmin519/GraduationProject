using System.Collections;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerSwordCombo : AbstractPlayerSkill
    {
        [SerializeField] private PoolItemSO slashVfxItem;
        [SerializeField] private PoolItemSO impactVfxItem;
        
        [SerializeField] private AnimParamSO[] comboClips;
        [SerializeField] private AnimationCurve[] comboCurves;
        [SerializeField] private float[] comboDurations;
        [SerializeField] private AssetNameSO[] comboEffects;
        
        [SerializeField] private float comboWindow = 0.4f; //이 시간안에 다시 입력하면 콤보가 이어진다.

        private AgentTrigger _trigger;
        private VfxModule _vfxModule;
        private AbstractDamageCaster _damageCaster;
        
        public float _attackSpeed = 1f;
        public int ComboCounter { get; set; } = 0; //현재 카운터

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _trigger = _player.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, "소드콤보 공격은 AgentTrigger 모듈이 필요합니다.");
            _vfxModule = _player.GetModule<VfxModule>();
            _damageCaster = GetComponentInChildren<AbstractDamageCaster>();
            Debug.Assert(_damageCaster != null, "데미지 캐스터가 없으면 SwordCombo 모듈이 정상작동 하지 않습니다.");
            _damageCaster.InitCaster(skillModule.Owner); //데미지 딜러를 기억하기 위해 필요하다.
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return NormalizedCooldown >= 1f && IsUsing == false;
        }

        public override void UseSkill(GameObject target = null)
        {
            base.UseSkill(target);
            bool comboCounterOver = ComboCounter >= comboClips.Length;
            bool comboWindowExhausted = Time.time >= _lastUseTime + comboWindow;

            //콤보 시간이 지났거나 콤보 카운트가 토탈 콤보를 넘어섰다면 0으로 초기화해준다.
            if (comboCounterOver || comboWindowExhausted)
            {
                ComboCounter = 0;
            }
            
            _vfxModule.PlayVfx(comboEffects[ComboCounter].AssetHash);
            _renderer.PlayClip(comboClips[ComboCounter].ParamHash, 0f, 0.05f);

            Vector3 mousePosition = _player.PlayerInput.GetWorldMousePosition();
            Vector3 direction = mousePosition - _player.transform.position;
            _movement.RotateTo(direction.normalized);
            
            StartCoroutine(SwordComboCoroutine());
        }

        private IEnumerator SwordComboCoroutine()
        {
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _trigger.OnDamageCast += HandleDamageCast;
            
            AnimationCurve comboCurve = comboCurves[ComboCounter];
            float comboDuration = comboDurations[ComboCounter];
            float currentDuration = 0f;
            Vector3 forward = _player.transform.forward;
            _movement.CanManualMove = false;
            WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
            while (IsUsing) //스킬을 사용중인 동안
            {
                float percent = currentDuration / comboDuration;
                currentDuration += Time.fixedDeltaTime;
                float force = comboCurve.Evaluate(percent);
                _movement.SetMovementVelocity(forward * force);
                yield return waitForFixedUpdate;
            }
            
            
            _movement.CanManualMove = true;
            _trigger.OnDamageCast -= HandleDamageCast;
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
        }
        
        private void HandleDamageCast()
        {
            Vector3 position = _damageCaster.transform.position;
            bool isHit = _damageCaster.CastDamage(position, transform.forward, SkillData);

            if (isHit)
            {
                _skillModule.CreateChannel.RaiseEvent(
                    CreateEvents.ShowPoolingEffect.InitData(slashVfxItem, _damageCaster.LastHitPosition, Quaternion.identity));
                _skillModule.CreateChannel.RaiseEvent(
                    CreateEvents.ShowPoolingEffect.InitData(impactVfxItem, _damageCaster.LastHitPosition, Quaternion.identity));
            }
            //위쪽에서 poolManager도 지워주세요.
        }

        private void HandleAnimationEnd() => StopSkill();

        public override void StopSkill()
        {
            ComboCounter++;
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            base.StopSkill();
        }
    }
}