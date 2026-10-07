using System;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    /// <summary>
    /// 여기서 지정하는 인덱스가 웹폰 애니메이션 레이어랑 연결되어있음
    /// </summary>
    public enum WeaponType
    {
        Sword = 0,
        Axe = 1,
        GrateSword = 2
    }
    
    public enum WeaponAttackType
    {
        Normal,
        Running
    }
}
