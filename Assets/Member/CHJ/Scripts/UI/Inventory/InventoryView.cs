using System.Collections.Generic;
using Member.CHJ.Scripts.UI.CommonElement;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Inventory
{
    public class InventoryView : UIView
    {
        [field: SerializeField] public SlotGroup Slots { get; private set; }
        [field: SerializeField] public Button AllTab { get; private set; }
        [field: SerializeField] public Button WeaponTab { get; private set; }
        [field: SerializeField] public Button ArmorTab { get; private set; }
        [SerializeField] private Image previewIcon;
        [SerializeField] private TMP_Text previewName;
        [SerializeField] private TMP_Text previewDescription;

        public void ShowItems(IReadOnlyList<InventoryItem> items)
        {
            Slots.SetCount(items.Count);
            for (int i = 0; i < items.Count; i++)
            {
                int count = items[i].StackSize;
                Slots[i].Set(items[i].ItemData.ItemIcon, count > 1 ? count.ToString() : "");
            }
        }

        public void ShowPreview(Sprite icon, string itemName, string description)
        {
            previewIcon.sprite = icon;
            previewIcon.enabled = icon != null;
            previewName.text = itemName;
            previewDescription.text = description;
        }
    }
}
