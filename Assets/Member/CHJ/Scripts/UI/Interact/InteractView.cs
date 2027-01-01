using TMPro;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Interact
{
    public class InteractView : UIView
    {
        [SerializeField, Tooltip("글자 길이에 맞춰 너비가 바뀐다")] private RectTransform box;
        [SerializeField] private TMP_Text label;
        [SerializeField, Tooltip("글자를 뺀 나머지 너비")] private float padding = 92f;

        public void SetText(string text)
        {
            if (label.text == text) return;
            label.text = text;
            // 짝수로 맞춰야 가운데에 놓아도 변이 흐려지지 않는다.
            float width = Mathf.Round((label.preferredWidth + padding) / 2f) * 2f;
            box.sizeDelta = new Vector2(width, box.sizeDelta.y);
        }
    }
}
