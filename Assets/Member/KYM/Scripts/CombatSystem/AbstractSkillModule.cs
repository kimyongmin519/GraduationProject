using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public abstract class AbstractSkillModule : MonoBehaviour, IModule
    {
        public ModuleOwner Owner { get; private set; }
        public event Action OnCurrentSkillEnd;
        public event Action<ISkill> OnSkillStarted;
        protected abstract bool CanStartSkill { get; }
        protected virtual bool CanTarget(GameObject target) => true;

        protected Dictionary<int, ISkill> _skillDict = new();
        private ISkill _currentSkill;
        protected ISkill CurrentSkill => _currentSkill;
        public bool IsUsingSkill => _currentSkill is { IsUsing: true };
        public SkillDataSO CurrentSkillData => IsUsingSkill ? _currentSkill.SkillData : null;
        public Vector3 CurrentSkillStartPosition { get; private set; }
        
        public virtual void Initialize(ModuleOwner owner)
        {
            Owner = owner;
            InitializeOwner(owner);

            _skillDict = GetComponentsInChildren<ISkill>()
                .ToDictionary(skill => skill.SkillData.skillIndex);

            foreach (ISkill skill in _skillDict.Values)
                skill.InitializeSkill(this);
        }

        public bool CanUseSkill(int skillIndex, GameObject target = null)
        {
            return _skillDict.TryGetValue(skillIndex, out ISkill skill)
                   && CanStartSkill && !IsUsingSkill && CanTarget(target) && skill.CanUseSkill(target);
        }

        public T GetSkill<T>() where T : class, ISkill => _skillDict.Values.OfType<T>().FirstOrDefault();
        
        protected abstract void InitializeOwner(ModuleOwner owner);
        public bool CanUseAnySkill(GameObject target = null)
        {
            foreach (int skillIndex in _skillDict.Keys)
            {
                if (CanUseSkill(skillIndex, target)) return true;
            }

            return false;
        }

        public void UseSkill(int skillIndex, GameObject target = null)
        {
            if (!CanUseSkill(skillIndex, target)) return;
            
            ClearCurrentSkill();
            ISkill skill = _skillDict[skillIndex];
            _currentSkill = skill;
            CurrentSkillStartPosition = Owner.transform.position;
            skill.OnSkillEnd += InvokeCurrentSkillEnd;
            skill.UseSkill(target);
            if (skill.IsUsing)
                OnSkillStarted?.Invoke(skill);
        }


        public void StopSkillIfNotFinished()
        {
            if (IsUsingSkill)
            {
                _currentSkill.StopSkill();
                return;
            }

            ClearCurrentSkill();
        }
        
        private void InvokeCurrentSkillEnd()
        {
            ClearCurrentSkill();
            OnCurrentSkillEnd?.Invoke();
        }

        private void ClearCurrentSkill()
        {
            if (_currentSkill == null) return;

            _currentSkill.OnSkillEnd -= InvokeCurrentSkillEnd;
            _currentSkill = null;
        }
    }
}
