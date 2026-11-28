using Member.KYM.Scripts.CombatSystem.WeaponSystem;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public class PlayerHeavyAttackSkill : AbstractPlayerSingleAttackSkill
    {
        protected override WeaponAttackType AttackType => WeaponAttackType.Heavy;
    }
}
