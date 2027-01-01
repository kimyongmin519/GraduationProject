using Member.CHJ.Scripts.UI.CommonElement;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Member.CHJ.Scripts.UI.Dialogue
{
    // 선택지 한 줄의 모습. 글자와 눌렀을 때 하는 일은 KDH의 ChoiceUI가 넣는다.
    public class ChoiceRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly Color Bone = new Color32(236, 230, 218, 255);
        private static readonly Color Dim = new Color32(171, 164, 174, 255);
        private static readonly Color Slab = new Color32(19, 17, 23, 252);
        private static readonly Color Raised = new Color32(59, 53, 67, 255);
        private static readonly Color Line = new Color32(143, 134, 133, 255);
        private static readonly Color DimLine = new Color32(90, 82, 96, 255);

        [SerializeField, Tooltip("왼쪽의 베인 조각")] private Plate tip;
        [SerializeField] private Plate plate;
        [SerializeField] private TMP_Text label;

        private void OnEnable() => SetPointed(false);
        public void OnPointerEnter(PointerEventData eventData) => SetPointed(true);
        public void OnPointerExit(PointerEventData eventData) => SetPointed(false);

        private void SetPointed(bool isPointed)
        {
            tip.color = isPointed ? Bone : Raised;
            plate.color = isPointed ? Raised : Slab;
            plate.SetTopLine(isPointed ? Line : DimLine);
            label.color = isPointed ? Bone : Dim;
        }
    }
}
