using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 튜토리얼에서 지금 장착해야 할 무기를 인벤토리에 알려준다.
    public class TutorialItemHighlight : MonoBehaviour
    {
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField, Tooltip("InventoryUI와 같은 채널")] private GameEventChannelSO playerChannel;

        private void OnEnable() => playerChannel.AddListener<HighlightRequestEvent>(HandleRequest);
        private void OnDisable() => playerChannel.RemoveListener<HighlightRequestEvent>(HandleRequest);

        private void HandleRequest(HighlightRequestEvent evt)
        {
            TutorialStep step = tutorialManager.CurrentStep;
            if (step == null) return;

            foreach (TutorialObjective objective in step.Objectives)
                if (objective.IsRunning && objective.ObjectiveData is EquipWeaponObjectiveDataSO equip)
                    evt.Provide(equip.TargetWeapon);
        }
    }
}
