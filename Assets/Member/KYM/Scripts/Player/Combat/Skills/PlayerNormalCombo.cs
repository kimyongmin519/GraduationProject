using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerNormalCombo : AbstractPlayerSkill
    {
        [SerializeField] private PoolItemSO slashVfxItem;
        [SerializeField] private PoolItemSO impactVfxItem;
        
        [SerializeField] private AnimParamSO[] comboClips;
        //[SerializeField] private AssetNameSO[] comboEffects;
        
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
            

            Vector3 mousePosition = _player.PlayerInput.GetWorldMousePosition();
            Vector3 direction = mousePosition - _player.transform.position;
            _movement.RotateTo(direction.normalized);
            _movement.CanManualMove = false;
            
            _renderer.PlayWeaponClip(comboClips[ComboCounter].ParamHash, 0f, 0.05f);
            
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _trigger.OnDamageCast += HandleDamageCast;
        }
        
        private void HandleDamageCast()
        {
            Vector3 position = _damageCaster.transform.position;
            bool isHit = _damageCaster.CastDamage(position, transform.forward, SkillData);
            //위쪽에서 poolManager도 지워주세요.
        }

        private void HandleAnimationEnd()
        {
            _movement.CanManualMove = true;
            _trigger.OnDamageCast -= HandleDamageCast;
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            StopSkill();
        }

        public override void StopSkill()
        {
            ComboCounter++;
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            base.StopSkill();
        }
    }
}