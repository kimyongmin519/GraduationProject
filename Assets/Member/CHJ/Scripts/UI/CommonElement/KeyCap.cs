using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 글자 길이에 맞춰 넓어지고, 누르면 금색으로 내려가는 키
    public class KeyCap : MonoBehaviour
    {
        private const float Depth = 4f;
        private static readonly Color Bone = new Color32(236, 230, 218, 255);
        private static readonly Color Gold = new Color32(240, 194, 92, 255);

        [SerializeField, Tooltip("아래로 보이는 옆면")] private Image side;
        [SerializeField] private Image face;
        [SerializeField] private TMP_Text label;

        private bool _isPressed;

        public void SetLabel(string text)
        {
            label.text = text;
            var rect = (RectTransform)transform;
            float height = rect.sizeDelta.y;
            float width = text.Length > 1 ? Mathf.Ceil(label.GetPreferredValues(text).x / 2f) * 2f + height / 2f : height;
            rect.sizeDelta = new Vector2(width, height);
            _isPressed = false;
            Refresh();
        }

        public void SetPressed(bool isPressed)
        {
            if (_isPressed == isPressed) return;
            _isPressed = isPressed;
            Refresh();
        }

        private void Refresh()
        {
            side.enabled = !_isPressed;
            face.color = _isPressed ? Gold : Bone;
            face.rectTransform.anchoredPosition = new Vector2(0f, _isPressed ? -Depth / 2f : Depth / 2f);
            label.rectTransform.anchoredPosition = new Vector2(0f, _isPressed ? 1f - Depth : 1f);
        }
    }
}
