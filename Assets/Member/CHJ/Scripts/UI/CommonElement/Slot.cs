using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 아이콘과 글자를 보여주는 공용 칸. 무엇을 담는지는 모른다.
    public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image frame;
        [SerializeField] private Image icon;
        [SerializeField, Tooltip("개수나 가격. 없으면 비워 둠")] private TMP_Text label;
        [SerializeField] private Button button;
        [SerializeField, Tooltip("고른 칸의 테두리")] private GameObject outline;
        [SerializeField, Tooltip("없으면 비워 둠")] private GameObject highlight;
        [SerializeField] private Sprite emptyFrame;
        [SerializeField] private Sprite normalFrame;
        [SerializeField, Tooltip("마우스를 올렸거나 고른 칸")] private Sprite brightFrame;
        [SerializeField] private Sprite equippedFrame;
        [SerializeField, Range(0f, 1f), Tooltip("끄는 동안 칸에 남는 아이콘의 투명도")] private float draggedAlpha = 0.2f;

        private bool _isEmpty = true;
        private bool _isHovered;
        private bool _isSelected;
        private bool _isEquipped;
        private bool _isDragging;

        public event Action Clicked;
        public event Action RightClicked;
        public event Action DragStarted;
        public event Action<Vector2> Dragged; // 화면 위치
        public event Action<Vector2> DragEnded;

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());

        private void OnDisable()
        {
            _isDragging = false;
            SetHovered(false);
        }

        public void Set(Sprite sprite, string text = "")
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            if (label != null) label.text = text;
            SetEmpty(false);
        }

        public void Clear()
        {
            Set(null);
            SetSelected(false);
            SetEquipped(false);
            SetHighlight(false);
            SetEmpty(true);
        }

        public void SetSelected(bool on)
        {
            _isSelected = on;
            outline.SetActive(on);
            RefreshFrame();
        }

        public void SetEquipped(bool on)
        {
            _isEquipped = on;
            RefreshFrame();
        }

        public void SetHighlight(bool on)
        {
            if (highlight != null) highlight.SetActive(on);
        }

        public void SetDragged(bool on)
        {
            Color color = icon.color;
            color.a = on ? draggedAlpha : 1f;
            icon.color = color;
        }

        public void OnPointerEnter(PointerEventData eventData) => SetHovered(true);
        public void OnPointerExit(PointerEventData eventData) => SetHovered(false);

        // Button은 왼쪽 클릭만 받는다.
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isEmpty && eventData.button == PointerEventData.InputButton.Right) RightClicked?.Invoke();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_isEmpty || eventData.button != PointerEventData.InputButton.Left) return;
            _isDragging = true;
            DragStarted?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (IsDraggedBy(eventData)) Dragged?.Invoke(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!IsDraggedBy(eventData)) return;
            _isDragging = false;
            DragEnded?.Invoke(eventData.position);
        }

        // 끄는 중에 다른 버튼을 눌러도 섞이지 않게 한다.
        private bool IsDraggedBy(PointerEventData eventData) =>
            _isDragging && eventData.button == PointerEventData.InputButton.Left;

        private void SetHovered(bool on)
        {
            _isHovered = on;
            RefreshFrame();
        }

        // 빈칸은 눌러도 반응하지 않는다.
        private void SetEmpty(bool on)
        {
            _isEmpty = on;
            button.interactable = !on;
            RefreshFrame();
        }

        private void RefreshFrame() =>
            frame.sprite = _isEmpty ? emptyFrame
                : _isEquipped ? equippedFrame
                : _isSelected || _isHovered ? brightFrame : normalFrame;
    }
}
