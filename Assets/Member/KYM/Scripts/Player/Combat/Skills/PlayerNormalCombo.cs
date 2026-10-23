using System.Collections.Generic;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.PJM.Scripts.Actor.Stat;
using Member.PJM.Scripts.Actor.Stat.Module;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerNormalCombo : AbstractPlayerSkill
    {
        [Header("히트 임팩트")]
        [SerializeField] private PoolItemSO impactVfxItem;
        
        [SerializeField] private float comboWindow = 0.4f; //이 시간안에 다시 입력하면 콤보가 이어진다.

        [Header("입력 버퍼 관련")]
        [Tooltip("공격 종료 시점부터 이 시간 안에 누른 입력이면 다음 타격을 이어감.")]
        [SerializeField, Min(0f)] private float inputBufferDuration = 0.2f;
        
        [Header("임시")]
        [SerializeField] private float staminaAmount;

        [Header("스탯 관련")]
        [SerializeField] private ActorStatModule statModule;
        private StatInfluenceCollection influenceCollection;
        
        private AgentTrigger _trigger;
        private OverlapDamageCaster _damageCaster;
        private IWeaponAttackProvider _attackProvider;
        private WeaponAttackSelection _currentAttack; //하나의 모듈로 빼기
        private AttackStepData _step;
        private bool _previousManualMove;
        private float _bufferedAttackTime = float.NegativeInfinity; //이건 음의 무한대이고 저장된 입력 타입이 아직 없다를 의미
        private StaminaModule _staminaModule;
        
        public float _attackSpeed = 1f;
        public int ComboCounter { get; set; } = 0; //현재 카운터

        public override void InitializeSkill(ISkillModule skillModule)
        {
            base.InitializeSkill(skillModule);
            _attackProvider = _player.GetModule<IWeaponAttackProvider>();
            _trigger = _player.GetModule<AgentTrigger>();
            Debug.Assert(_trigger != null, "소드콤보 공격은 AgentTrigger 모듈이 필요합니다.");
            _damageCaster = GetComponentInChildren<OverlapDamageCaster>();
            _damageCaster.InitCaster(_player);

            influenceCollection = new StatInfluenceCollection();
            
            /*influenceCollection.Add(new StatInfluenceInstance(statModule.GetSubStat(_skillModule.DamageStat)
                , StatInfluenceType.Modifier, _currentAttack.BaseDamage)
                ); // <- 내일 선한쌤께 질문*/
        }

        public override bool CanUseSkill(GameObject target = null)
        {
            return NormalizedCooldown >= 1f && !IsUsing && _attackProvider != null
                && _trigger != null && _damageCaster != null
                && _attackProvider.TryGetAttack(WeaponAttackType.Normal, out var attack)
                && _player.StaminaModule.CanUseStamina(staminaAmount);
        }

        public override void UseSkill(GameObject target = null)
        {
            if (!CanUseSkill(target) || !_player.StaminaModule.TryUseStamina(staminaAmount)) return;
            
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
            _previousManualMove = _movement.CanManualMove;
            _movement.CanManualMove = false;
            _movement.SetMovementVelocity(Vector3.zero);
            
            
            _bufferedAttackTime = float.NegativeInfinity;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            _trigger.OnDamageCastStart += HandleDamageCastStart;
            _trigger.OnDamageCastEnd += HandleDamageCastEnd;
            _damageCaster.OnHit += HandleHit;
            PlayCurrentStep();
        }

        public void BufferNextAttack()
        {
            _bufferedAttackTime = Time.time;
        }

        private void PlayCurrentStep()
        {
            _damageCaster.EndDamageCast();
            _step = _currentAttack.AttackData.AttackSteps[ComboCounter];
            Vector3 direction = _player.PlayerInput.GetWorldMousePosition() - _player.transform.position;
            _movement.RotateTo(direction);
            _renderer.PlayWeaponClip(_step.animationParam.ParamHash, 0f, 0.05f);
        }
        
        private bool IsCurrentStep(AnimationEvent animationEvent)
        {
            AnimatorStateInfo state = animationEvent.animatorStateInfo;
            return state.shortNameHash == _step.animationParam.ParamHash
                || state.fullPathHash == _step.animationParam.ParamHash;
        }

        private void HandleHit(DamageData damage)
        {
            if (impactVfxItem == null) return;

            Quaternion rotation = Quaternion.LookRotation(damage.HitNormal);
            _skillModule.CreateChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                impactVfxItem, damage.HitPoint, rotation));
        }
        

        private void HandleDamageCastStart(AnimationEvent animationEvent)
        {
            /*DamageData damageData =
                _currentAttack.CreateDamage(_step, _player, _player.transform.forward,
                    statModule.GetSubStat(_skillModule.DamageStat).CurrentValue); //보류*/

            DamageData damageData =
                _currentAttack.CreateDamage(_step, _player, _player.transform.forward);   
            
            _damageCaster.BeginDamageCast(damageData);
        }

        private void HandleDamageCastEnd(AnimationEvent animationEvent)
        {
            _damageCaster.EndDamageCast();
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            // 블렌딩 중 이전 타격에서 발생한 종료 이벤트는 무시
            if (!IsCurrentStep(animationEvent)) return;

            bool hasBufferedAttack = Time.time - _bufferedAttackTime <= inputBufferDuration;
            bool hasNextStep = ComboCounter + 1 < _currentAttack.AttackData.AttackSteps.Length;
            _bufferedAttackTime = float.NegativeInfinity;

            if (hasBufferedAttack && hasNextStep && _player.StaminaModule.TryUseStamina(staminaAmount))
            {
                ComboCounter++;
                PlayCurrentStep();
                return;
            }
            StopSkill();
        }

        public override void StopSkill()
        {
            if (!IsUsing) return;
            _bufferedAttackTime = float.NegativeInfinity;
            ComboCounter++;
            _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
            _trigger.OnDamageCastStart -= HandleDamageCastStart;
            _trigger.OnDamageCastEnd -= HandleDamageCastEnd;
            _damageCaster.OnHit -= HandleHit;
            _damageCaster.EndDamageCast();
            _movement.CanManualMove = _previousManualMove;
            base.StopSkill();
        }

        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }
    }
}
