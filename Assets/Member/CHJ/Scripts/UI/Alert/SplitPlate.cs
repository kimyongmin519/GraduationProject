using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Alert
{
    // 같은 판과 글자를 두 벌 놓고 위아래 반쪽씩만 보여준다. 갈라지면 두 벌을 반대로 옮긴다.
    [ExecuteAlways]
    public class SplitPlate : MonoBehaviour
    {
        [Serializable]
        private struct Half
        {
            public RectTransform plate;
            [Tooltip("글자를 반쪽만 보여주는 RectMask2D")] public RectTransform window;
            public TMP_Text label;
        }

        [SerializeField] private Half top;
        [SerializeField] private Half bottom;
        [SerializeField, Tooltip("판을 베고 지나가는 선")] private Graphic line;
        [SerializeField, Tooltip("판의 너비에서 글자를 뺀 나머지. 0이면 너비를 바꾸지 않는다")] private float padding;

        [Header("다 갈라졌을 때 (Open = 1)")]
        [SerializeField, Tooltip("판이 옆으로 가는 거리")] private float plateShift = 7f;
        [SerializeField, Tooltip("글자가 옆으로 가는 거리")] private float textShift = 2f;
        [SerializeField, Tooltip("글자가 벤 자리에서 위아래로 지워지는 높이")] private float textGap = 2.5f;

        private DrivenRectTransformTracker _tracker;
        private float _open;

        // 0이면 온전하고 1이면 다 갈라진 모습
        public float Open
        {
            get => _open;
            set
            {
                _open = value;
                Move(top, -value);
                Move(bottom, value);
            }
        }

        private void OnEnable()
        {
            Drive(top);
            Drive(bottom);
        }

        private void OnDisable() => _tracker.Clear();

        public void Set(string text, Color color, Color lineColor)
        {
            top.label.text = bottom.label.text = text;
            top.label.color = bottom.label.color = color;
            line.color = lineColor;
            if (padding <= 0f) return;

            var rect = (RectTransform)transform;
            // 짝수로 맞춰야 가운데에 놓아도 변이 흐려지지 않는다.
            float width = Mathf.Round((top.label.preferredWidth + padding) / 2f) * 2f;
            rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
        }

        // 가리는 창만 위아래로 가고 글자는 제자리에 있게 반대로 옮긴다.
        private void Move(Half half, float amount)
        {
            half.plate.anchoredPosition = new Vector2(plateShift * amount, 0f);
            half.window.anchoredPosition = new Vector2(0f, -textGap * amount);
            half.label.rectTransform.anchoredPosition = new Vector2(textShift * amount, textGap * amount);
        }

        // 미리보기에서 옮긴 자리가 씬과 프리팹에 저장되지 않게 한다.
        private void Drive(Half half)
        {
            if (half.label == null) return; // 컴포넌트를 처음 붙였을 때
            _tracker.Add(this, half.plate, DrivenTransformProperties.AnchoredPosition);
            _tracker.Add(this, half.window, DrivenTransformProperties.AnchoredPosition);
            _tracker.Add(this, half.label.rectTransform, DrivenTransformProperties.AnchoredPosition);
        }
    }
}
