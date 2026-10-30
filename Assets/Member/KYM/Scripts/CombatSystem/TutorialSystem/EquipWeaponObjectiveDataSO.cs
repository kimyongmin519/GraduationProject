using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(
        fileName = "Equip Weapon Objective",
        menuName = "KymSO/Tutorial/Equip Weapon Objective")]
    public class EquipWeaponObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField]
        public WeaponDataSO TargetWeapon { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new EquipWeaponObjective(this, context);
        }
    }
}
