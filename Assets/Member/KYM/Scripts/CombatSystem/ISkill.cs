using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public interface ISkill
    {
        event Action OnSkillEnd;
        SkillDataSO SkillData { get; }
        bool IsUsing { get; }
        
        float NormalizedCooldown { get; } // 0~1로 표현되는 쿨다운 값 1이면 사용 가능
        
        void InitializeSkill(AbstractSkillModule skillModule);
        bool CanUseSkill(GameObject target = null);
        void UseSkill(GameObject target = null);
        void StopSkill(); //강제 종료
    }
}