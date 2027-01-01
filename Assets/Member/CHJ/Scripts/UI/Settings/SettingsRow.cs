using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 설정의 한 줄. 고른 줄만 밝다.
    public class SettingsRow : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler
    {
        private static readonly Color Bone = new Color32(236, 230, 218, 255);
        private static readonly Color Dim = new Color32(171, 164, 174, 255);
        private static readonly Color Raised = new Color32(38, 34, 45, 255);
        private static readonly Color Bright = new Color32(59, 53, 67, 255);

        [field: SerializeField, Tooltip("고르면 화면 아래에 나오는 말")] public string Description { get; private set; }

        [SerializeField, Tooltip("고른 줄의 바탕")] private GameObject highlight;
        [SerializeField, Tooltip("고르면 밝아지는 글자와 막대")] private Graphic[] contents;
        [SerializeField, Tooltip("고르면 밝아지는 상자. 없으면 비워 둔다")] private Graphic box;

        public event Action<SettingsRow> Pointed;

        public void OnPointerEnter(PointerEventData eventData) => Point(eventData);
        // 막대를 놓은 뒤에는 새로 들어오지 않아서 움직임도 본다.
        public void OnPointerMove(PointerEventData eventData) => Point(eventData);

        public void SetSelected(bool isSelected)
        {
            highlight.SetActive(isSelected);
            foreach (Graphic content in contents) content.color = isSelected ? Bone : Dim;
            if (box != null) box.color = isSelected ? Bright : Raised;
        }

        // 막대를 끄는 동안에는 다른 줄을 지나가도 고른 줄이 그대로다.
        private void Point(PointerEventData eventData)
        {
            if (!eventData.dragging) Pointed?.Invoke(this);
        }
    }
}
