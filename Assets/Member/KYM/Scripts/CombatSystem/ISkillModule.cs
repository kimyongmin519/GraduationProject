using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public interface ISkillModule
    {
        ModuleOwner Owner { get; }
        bool IsUsingSkill { get; }

        event Action OnCurrentSkillEnd;
        bool CanUseAnySkill(GameObject target = null);
        bool CanUseSkill(int skillIndex, GameObject target = null); 
        void UseSkill(int skillIndex, GameObject target = null);
        void InvokeSkillEnd();
        void StopSkillIfNotFinished(); //스킬이 종료되지 않았다면 종료시키는 메서드
    }
}
