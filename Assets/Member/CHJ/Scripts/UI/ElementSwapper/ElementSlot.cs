using System;
using Member.CHJ.Scripts.UI.CommonElement;
using Member.PJM.Scripts.Actor;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.ElementSwapper
{
    // 마우스는 제자리에 있는 뒤판이 받는다. 움직이는 조각이 받으면 가장자리에서 떨린다.
    public class ElementSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private static readonly Color Ink = new Color32(19, 17, 23, 255);
        private static readonly Color Bone = new Color32(236, 230, 218, 255);
        private static readonly Color Dim = new Color32(171, 164, 174, 255);

        [field: SerializeField] public ElementDataSO Element { get; private set; }

        [SerializeField, Tooltip("벤 면을 따라 움직이는 부분")] private RectTransform piece;
        [SerializeField] private Plate plate;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text label;
        [SerializeField, Tooltip("가리켰을 때 움직이는 거리")] private Vector2 pointedOffset;
        [SerializeField, Tooltip("지금 원소일 때 움직이는 거리")] private Vector2 currentOffset;

        private bool _isCurrent;
        private bool _isPointed;

        public event Action<ElementDataSO> Clicked;
        // 벗어나면 null
        public event Action<ElementDataSO> Pointed;

        private void Awake()
        {
            icon.sprite = Element.icon;
            label.text = Element.displayName;
        }

        private void OnDisable() => _isPointed = false;

        public void SetCurrent(bool isCurrent)
        {
            _isCurrent = isCurrent;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData) => SetPointed(true);
        public void OnPointerExit(PointerEventData eventData) => SetPointed(false);

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Clicked?.Invoke(Element);
        }

        private void SetPointed(bool isPointed)
        {
            _isPointed = isPointed;
            Refresh();
            Pointed?.Invoke(isPointed ? Element : null);
        }

        private void Refresh()
        {
            Color color = ElementStyle.GetColor(Element.type);
            piece.anchoredPosition = _isCurrent ? currentOffset : _isPointed ? pointedOffset : Vector2.zero;
            plate.color = _isCurrent ? color : Color.Lerp(color, Ink, _isPointed ? 0.35f : 0.72f);
            plate.SetLine(_isCurrent ? Bone : Color.Lerp(color, _isPointed ? Bone : Ink, _isPointed ? 0.35f : 0.2f), _isCurrent ? 3f : 2f);
            label.color = _isCurrent || _isPointed ? Bone : Dim;
        }
    }
}
