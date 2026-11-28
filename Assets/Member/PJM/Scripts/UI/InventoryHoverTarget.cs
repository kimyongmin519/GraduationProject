using UnityEngine;
using UnityEngine.EventSystems;

namespace Member.PJM.Scripts.UI
{
    public sealed class InventoryHoverTarget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private InventoryInteractionMenuUI menu;
        [SerializeField] private bool menuTarget;

        public void OnPointerEnter(PointerEventData eventData) => menu.SetPointerOver(menuTarget, true);
        public void OnPointerExit(PointerEventData eventData) => menu.SetPointerOver(menuTarget, false);
        private void OnDisable() { if (menu != null) menu.SetPointerOver(menuTarget, false); }
    }
}
