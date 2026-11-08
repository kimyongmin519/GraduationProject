using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerRunningAttackSkill : AbstractPlayerSingleAttackSkill
    {
        protected override WeaponAttackType AttackType => WeaponAttackType.Running;
    }
}
