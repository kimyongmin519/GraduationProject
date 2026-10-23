using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player.Combat.Skills;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Player
{
    public class PlayerSkillModule : MonoBehaviour, IModule, ISkillModule, IAfterInitModule
    {
        [SerializeField] private AnimParamSO attackSpeedParam;
        [SerializeField] private ActorSubStatSO attackSpeedStat;
        [field: SerializeField] public GameEventChannelSO CreateChannel { get; private set; }
        
        [Header("스탯 관련")] //나중에 몇개 더 추가 예정
        [field: FormerlySerializedAs("<StrengthStat>k__BackingField")]
        [field:SerializeField] public ActorSubStatSO DamageStat { get; private set; }
        
        public ModuleOwner Owner { get; private set; }
        public PlayerController Player { get; private set; }
        public event Action OnCurrentSkillEnd;

        private IActorStatModule _statModule;
        private IRenderer _renderer;

        private Dictionary<int, ISkill> _skillDict;
        private ISkill _currentSkill;
        private IWeaponAttackProvider _attackProvider;
        public bool IsUsingSkill => _currentSkill is { IsUsing: true };
        private float _atkSpeed = 1f;
        
        public void Initialize(ModuleOwner owner)
        {
            Owner = owner;
            Player = owner as PlayerController;
            _attackProvider = owner.GetModule<IWeaponAttackProvider>();
            Debug.Assert(Player != null, "플레이어 스킬 모듈은 플레이어의 자식으로 존재해야 합니다.");
            _statModule = Owner.GetModule<IActorStatModule>();
            Debug.Assert(_statModule != null, "스킬 구동을 위한 필수 스탯모듈 누락");
            _renderer = Owner.GetModule<IRenderer>();

            _skillDict = GetComponentsInChildren<ISkill>()
                .ToDictionary(skill => skill.SkillData.skillIndex);
            
            foreach(ISkill skill in _skillDict.Values)
                skill.InitializeSkill(this);
        }

        public void AfterInit()
        {
            Player.PlayerInput.OnAttackKeyPressed += HandleAttackKeyPressed;
            Player.PlayerInput.OnSlideKeyPressed += HandleSlideKeyPressed;

            /*_atkSpeed = _statModule.SubscribeStat(attackSpeedStat.AssetIndex, HandleAttackSpeedChange
                , attackSpeedStat.BaseValue);*/
            _renderer.Animator.SetFloat(attackSpeedParam.ParamHash, _atkSpeed);
        }


        private void OnDestroy()
        {
            if (Player != null && Player.PlayerInput != null)
            {
                Player.PlayerInput.OnAttackKeyPressed -= HandleAttackKeyPressed;
                Player.PlayerInput.OnSlideKeyPressed -= HandleSlideKeyPressed;
            }
            //_statModule?.UnSubscribeStat(attackSpeedStat.AssetIndex, HandleAttackSpeedChange);
        }

        /*private void HandleAttackSpeedChange(StatSO stat, float currentValue, float prevValue)
        {
            _atkSpeed = currentValue;
            _renderer.Animator.SetFloat(attackSpeedParam.ParamName, _atkSpeed);
        }*/
        private void HandleSlideKeyPressed()
        {
            if (CanUseSkill(1))
            {
                // 이동 상태의 방향을 사용한 뒤 스킬 상태로 전환한다.
                UseSkill(1);
                Player.ChangeState(FSM.PlayerState.SKILL, 0);
            }
        }

        private void HandleAttackKeyPressed()
        {
            if (_currentSkill is PlayerNormalCombo { IsUsing: true } combo)
            {
                combo.BufferNextAttack();
                return;
            }
            bool runningAttack = Player.IsRunning && _attackProvider != null
                && _attackProvider.TryGetAttack(WeaponAttackType.Running, out _);
            int skillIndex = runningAttack ? 2 : 0;
            if (CanUseSkill(skillIndex))
            {
                Player.ChangeState(FSM.PlayerState.SKILL, 0); //스킬은 애니메이션을 스킬에서 조절
                UseSkill(skillIndex);
            }
        }

        public bool CanUseAnySkill(GameObject target = null)
        {
            if (_skillDict == null) return false;

            foreach (int skillIndex in _skillDict.Keys)
            {
                if (CanUseSkill(skillIndex, target)) return true;
            }

            return false;
        }

        public bool CanUseSkill(int skillIndex, GameObject target = null)
        {
            if (Player.IsDead || Player.IsHit || Player.IsInIntro) return false;
            if (_currentSkill is { IsUsing: true })
                return false; //현재 스킬이 있고 사용중이라면 아직 캔슬 구현 안했으니 사용하지 마라.

            if (_skillDict.TryGetValue(skillIndex, out ISkill skill))
            {
                return skill.CanUseSkill(target);
            }

            return false;
        }

        public void UseSkill(int skillIndex, GameObject target = null)
        {
            if (!CanUseSkill(skillIndex, target)) return;
            if (_skillDict.TryGetValue(skillIndex, out ISkill skill))
            {
                if (_currentSkill != null)
                    _currentSkill.OnSkillEnd -= HandleCurrentSkillEnd;
                _currentSkill = skill;
                _currentSkill.OnSkillEnd += HandleCurrentSkillEnd;
                _currentSkill.UseSkill(target);
            }
        }

        private void HandleCurrentSkillEnd()
        {
            _currentSkill.OnSkillEnd -= HandleCurrentSkillEnd;
            InvokeSkillEnd();
            _currentSkill = null;
        }

        public void InvokeSkillEnd() => OnCurrentSkillEnd?.Invoke();
        public void StopSkillIfNotFinished()
        {
            if (_currentSkill != null)
            {
                _currentSkill.StopSkill();
                _currentSkill = null;
            }
        }
    }
}
