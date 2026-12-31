using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 아이콘과 글자를 보여주는 공용 칸. 무엇을 담는지는 모른다.
    public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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

        private bool _isEmpty = true;
        private bool _isHovered;
        private bool _isSelected;
        private bool _isEquipped;

        public event Action Clicked;

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());
        private void OnDisable() => SetHovered(false);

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

        public void OnPointerEnter(PointerEventData eventData) => SetHovered(true);
        public void OnPointerExit(PointerEventData eventData) => SetHovered(false);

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
