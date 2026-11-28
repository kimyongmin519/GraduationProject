using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [CreateAssetMenu(fileName = "ItemPickedObjective", menuName = "KymSO/Tutorial/Item Picked Objective")]
    public class ItemPickedObjectiveDataSO : TutorialObjectiveDataSO
    {
        [field: SerializeField] public SaveIdDataSO TargetPickup { get; private set; }

        public override TutorialObjective CreateRuntime(TutorialContext context)
        {
            return new ItemPickedObjective(this, context);
        }
    }
}
