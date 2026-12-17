using System;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    [Flags]
    public enum PlayerInputMask
    {
        [InspectorName("없음")] None = 0,
        [InspectorName("이동")] Move = 1 << 0,
        [InspectorName("일반 공격")] Attack = 1 << 1,
        [InspectorName("강공격")] HeavyAttack = 1 << 2,
        [InspectorName("달리기 공격")] RunningAttack = 1 << 3,
        [InspectorName("구르기")] Roll = 1 << 4,
        [InspectorName("달리기")] Sprint = 1 << 5,
        [InspectorName("상호작용")] Interact = 1 << 6,
        [InspectorName("스킬 키")] Skill = 1 << 7,
        [InspectorName("인벤토리")] Inventory = 1 << 8,
        [InspectorName("락온")] LockOn = 1 << 9,
        [InspectorName("전체")] All = Move | Attack | HeavyAttack | RunningAttack | Roll | Sprint | Interact | Skill | Inventory | LockOn
    }
}
