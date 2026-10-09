using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerNormalCombo : AbstractPlayerSkill
    {
        [SerializeField] private PoolItemSO slashVfxItem;
        [SerializeField] private PoolItemSO impactVfxItem;
        
        //[SerializeField] private AssetNameSO[] comboEffects;
        
        [SerializeField] private float comboWindow = 0.4f; //이 시간안에 다시 입력하면 콤보가 이어진다.

        private AgentTrigger _trigger;
        private VfxModule _vfxModule;
        private AbstractDamageCaster _damageCaster;
        private IWeaponAttackProvider _attackProvider;
        private WeaponAttackSelection _currentAttack;
        private AttackStepData _step;
        private bool _previousManualMove;
        
        public float _attackSpeed = 1f;
        public int ComboCounter { get; set; } = 0; //현재 카운터

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _attackProvider = _player.GetModule<IWeaponAttackProvider>();
            _trigger = _player.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, "소드콤보 공격은 AgentTrigger 모듈이 필요합니다.");
            _vfxModule = _player.GetModule<VfxModule>();
            _damageCaster = GetComponentInChildren<AbstractDamageCaster>();
            Debug.Assert(_damageCaster != null, "데미지 캐스터가 없으면 SwordCombo 모듈이 정상작동 하지 않습니다.");
            _damageCaster.InitCaster(skillModule.Owner); //데미지 딜러를 기억하기 위해 필요하다.
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return NormalizedCooldown >= 1f && !IsUsing && _attackProvider != null
                && _trigger != null && _damageCaster != null
                && _attackProvider.TryGetAttack(WeaponAttackType.Normal, out var attack)
                && attack.AttackData.IsValid;
        }

        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target)) return;
            
            _attackProvider.TryGetAttack(WeaponAttackType.Normal, out var attack);
            _currentAttack = attack;
            base.UseSkill(target);
            bool comboCounterOver = ComboCounter < 0 || ComboCounter >= _currentAttack.AttackData.AttackSteps.Length;
            bool comboWindowExhausted = Time.time >= _lastUseTime + comboWindow;

            //콤보 시간이 지났거나 콤보 카운트가 토탈 콤보를 넘어섰다면 0으로 초기화해준다.
            if (comboCounterOver || comboWindowExhausted)
            {
                ComboCounter = 0;
            }
            _step = _currentAttack.AttackData.AttackSteps[ComboCounter];
            

            Vector3 mousePosition = _player.PlayerInput.GetWorldMousePosition();
            Vector3 direction = mousePosition - _player.transform.position;
            _movement.RotateTo(direction.normalized);
            _previousManualMove = _movement.CanManualMove;
            _movement.CanManualMove = false;
            _movement.SetMovementVelocity(Vector3.zero);
            
            
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _trigger.OnDamageCast += HandleDamageCast;
            _renderer.PlayWeaponClip(_step.animationParam.ParamHash, 0f, 0.05f);
        }
        
        private void HandleDamageCast()
        {
            if (!IsUsing) return;
            Vector3 position = _damageCaster.transform.position;
            DamageData damage = _currentAttack.CreateDamage(_step, _player, _player.transform.forward);
            bool isHit = _damageCaster.CastDamage(position, _player.transform.forward, damage);
            //위쪽에서 poolManager도 지워주세요.
        }

        private void HandleAnimationEnd()
        {
            StopSkill();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            ComboCounter++;
            _trigger.OnAnimationEnd -= HandleAnimationEnd;
            _trigger.OnDamageCast -= HandleDamageCast;
            _movement.CanManualMove = _previousManualMove;
            base.StopSkill();
        }

        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }
    }
}
