using System;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    /// <summary>
    /// 플레이어 애니메이션 레이어와 같은 값을 사용한다. 0번은 맨손이다.
    /// </summary>
    public enum WeaponType
    {
        Hand = 0,
        Sword = 1,
        Axe = 2,
        GrateSword = 3,
    }
    
    public enum WeaponAttackType
    {
        Normal,
        Running,
        Heavy
    }
}
