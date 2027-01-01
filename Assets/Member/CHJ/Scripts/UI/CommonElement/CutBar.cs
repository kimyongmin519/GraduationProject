using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 값의 자리에서 벤 막대. 왼쪽이 남은 양이고, 벤 뒤쪽은 조금 내려앉는다.
    [RequireComponent(typeof(CanvasRenderer))]
    public class CutBar : MaskableGraphic
    {
        private static readonly List<Vector2> Points = new();

        [SerializeField, Range(0f, 1f)] private float value = 1f;
        [SerializeField, Tooltip("왼쪽 끝이 1 내려갈 때 오른쪽으로 가는 거리")] private float leftLean;
        [SerializeField, Tooltip("벤 자리가 1 내려갈 때 오른쪽으로 가는 거리")] private float cutLean = 0.5f;
        [SerializeField, Min(0f)] private float gap = 4f;
        [SerializeField, Min(0f), Tooltip("벤 뒤쪽이 내려앉는 거리")] private float sink = 3f;
        [SerializeField] private Color restColor = new Color32(23, 20, 27, 255);
        [SerializeField, Min(0f), Tooltip("바깥에 두르는 선")] private float lineWidth = 2f;
        [SerializeField] private Color lineColor = new Color32(179, 169, 159, 255);
        [SerializeField, Tooltip("방금 줄어든 만큼 남는 잔상")] private Color lagColor = new Color32(217, 138, 124, 255);

        private float _lag;

        public float Value
        {
            get => value;
            set
            {
                this.value = Mathf.Clamp01(value);
                SetVerticesDirty();
            }
        }

        // 잔상의 오른쪽 끝. 지금 값보다 작으면 보이지 않는다.
        public float Lag
        {
            get => _lag;
            set
            {
                _lag = Mathf.Clamp01(value);
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float pixel = canvas != null ? 1f / canvas.scaleFactor : 1f;
            if (lineWidth > 0f)
            {
                DrawRest(vh, rect, lineColor, pixel, lineWidth);
                DrawLeft(vh, rect, lineColor, pixel, lineWidth);
            }
            DrawRest(vh, rect, restColor, pixel, 0f);
            DrawLeft(vh, rect, color, pixel, 0f);
            DrawLag(vh, rect, pixel);
        }

        private void DrawLeft(VertexHelper vh, Rect rect, Color fill, float pixel, float expand)
        {
            if (value <= 0f) return;
            Polygon.SetBox(Points, rect, leftLean, cutLean);
            if (value < 1f) CutAt(rect, value, gap / 2f, true);
            Polygon.Fill(vh, Points, fill, pixel, expand);
        }

        private void DrawRest(VertexHelper vh, Rect rect, Color fill, float pixel, float expand)
        {
            if (value >= 1f) return;
            Polygon.SetBox(Points, rect, leftLean, cutLean);
            if (value > 0f) CutAt(rect, value, gap / 2f, false);
            Polygon.Move(Points, Vector2.down * sink);
            Polygon.Fill(vh, Points, fill, pixel, expand);
        }

        private void DrawLag(VertexHelper vh, Rect rect, float pixel)
        {
            if (_lag <= value) return;
            Polygon.SetBox(Points, rect, leftLean, cutLean);
            if (value > 0f) CutAt(rect, value, gap / 2f, false);
            if (_lag < 1f) CutAt(rect, _lag, 0f, true);
            Polygon.Move(Points, Vector2.down * sink);
            Polygon.Fill(vh, Points, lagColor, pixel);
        }

        // ratio 자리에서 margin만큼 떨어져 베고, 왼쪽이나 오른쪽만 남긴다.
        private void CutAt(Rect rect, float ratio, float margin, bool keepLeft)
        {
            Vector2 point = new(Mathf.Lerp(rect.xMin + gap, rect.xMax, ratio), rect.center.y);
            Vector2 normal = new Vector2(1f, cutLean).normalized * (keepLeft ? 1f : -1f);
            Polygon.Cut(Points, point - normal * margin, normal);
        }
    }
}
