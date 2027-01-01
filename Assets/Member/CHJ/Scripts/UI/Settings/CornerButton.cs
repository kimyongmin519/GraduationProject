using Member.CHJ.Scripts.UI.CommonElement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 판에서 잘려 나간 귀퉁이. 가장자리에서 떨리지 않게 마우스는 제자리에 있는 뒤판이 받는다.
    public class CornerButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly Color Raised = new Color32(38, 34, 45, 255);
        private static readonly Color Blood = new Color32(176, 40, 47, 255);

        [SerializeField, Tooltip("가리키면 떨어지는 조각")] private Plate piece;
        [SerializeField, Tooltip("가리켰을 때 움직이는 거리")] private Vector2 pointedOffset = new(6f, 6f);

        private void OnDisable() => SetPointed(false);
        public void OnPointerEnter(PointerEventData eventData) => SetPointed(true);
        public void OnPointerExit(PointerEventData eventData) => SetPointed(false);

        private void SetPointed(bool isPointed)
        {
            piece.color = isPointed ? Blood : Raised;
            piece.rectTransform.anchoredPosition = isPointed ? pointedOffset : Vector2.zero;
        }
    }
}
