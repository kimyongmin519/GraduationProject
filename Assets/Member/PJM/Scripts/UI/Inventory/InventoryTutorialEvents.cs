using GGMLib.EventSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.PJM.Scripts.UI.Inventory
{
    public sealed class InventoryTutorialHighlightChanged : GameEvent
    {
        public AbstractItemDataSO Item { get; }
        public bool Highlight { get; }
        public InventoryTutorialHighlightChanged(AbstractItemDataSO item, bool highlight)
        { Item = item; Highlight = highlight; }
    }

    public sealed class InventoryTutorialHighlightSyncRequested : GameEvent { }

    public sealed class InventoryTutorialItemInteracted : GameEvent
    {
        public AbstractItemDataSO Item { get; }
        public InventoryTutorialItemInteracted(AbstractItemDataSO item) { Item = item; }
    }
}
