using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Inventory
{
    // 튜토리얼 단계와 인벤토리 표시를 이벤트 채널로 연결한다.
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class TutorialInventoryHighlight : MonoBehaviour
    {
        [Serializable]
        private struct StepItem
        {
            public TutorialStepDataSO step;
            public AbstractItemDataSO item;
        }

        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private GameEventChannelSO inventoryChannel;
        [SerializeField] private StepItem[] stepItems;

        private readonly HashSet<AbstractItemDataSO> _activeItems = new();
        private readonly HashSet<AbstractItemDataSO> _interactedItems = new();

        private void OnEnable()
        {
            if (tutorialManager == null || inventoryChannel == null) return;
            tutorialManager.OnStepStarted += HandleStepStarted;
            tutorialManager.OnProgressRestored += HandleProgressRestored;
            tutorialManager.OnTutorialCompleted?.AddListener(HandleTutorialCompleted);
            inventoryChannel.AddListener<InventoryTutorialItemInteracted>(HandleItemInteracted);
            inventoryChannel.AddListener<InventoryTutorialHighlightSyncRequested>(HandleSyncRequested);
            if (tutorialManager.CurrentStep != null && tutorialManager.CurrentStep.IsRunning)
                HandleStepStarted(tutorialManager.CurrentStep);
        }

        private void OnDisable()
        {
            if (tutorialManager != null)
            {
                tutorialManager.OnStepStarted -= HandleStepStarted;
                tutorialManager.OnProgressRestored -= HandleProgressRestored;
                tutorialManager.OnTutorialCompleted?.RemoveListener(HandleTutorialCompleted);
            }
            if (inventoryChannel == null) return;
            inventoryChannel.RemoveListener<InventoryTutorialItemInteracted>(HandleItemInteracted);
            inventoryChannel.RemoveListener<InventoryTutorialHighlightSyncRequested>(HandleSyncRequested);
            ClearHighlights();
        }

        private void HandleStepStarted(TutorialStep step)
        {
            if (stepItems == null) return;
            foreach (StepItem entry in stepItems)
            {
                if (entry.step != step.StepData || entry.item == null || _interactedItems.Contains(entry.item)) continue;
                if (_activeItems.Add(entry.item))
                    inventoryChannel.RaiseEvent(new InventoryTutorialHighlightChanged(entry.item, true));
            }
        }

        private void HandleItemInteracted(InventoryTutorialItemInteracted evt)
        {
            if (evt.Item == null || !_activeItems.Remove(evt.Item)) return;
            _interactedItems.Add(evt.Item);
            inventoryChannel.RaiseEvent(new InventoryTutorialHighlightChanged(evt.Item, false));
        }

        private void HandleSyncRequested(InventoryTutorialHighlightSyncRequested evt)
        {
            foreach (AbstractItemDataSO item in _activeItems)
                inventoryChannel.RaiseEvent(new InventoryTutorialHighlightChanged(item, true));
        }

        private void HandleProgressRestored()
        {
            ClearHighlights();
            _interactedItems.Clear();
        }

        private void HandleTutorialCompleted() => ClearHighlights();

        private void ClearHighlights()
        {
            foreach (AbstractItemDataSO item in _activeItems)
                if (item != null) inventoryChannel.RaiseEvent(new InventoryTutorialHighlightChanged(item, false));
            _activeItems.Clear();
        }
    }
}
