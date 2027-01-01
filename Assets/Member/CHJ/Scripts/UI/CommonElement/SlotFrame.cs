using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 칸의 판. 빈칸은 가라앉고, 장착한 칸은 왼쪽 아래 귀퉁이가 베인다.
    [RequireComponent(typeof(CanvasRenderer))]
    public class SlotFrame : MaskableGraphic
    {
        private static readonly Color Empty = new Color32(27, 24, 32, 255);
        private static readonly Color Filled = new Color32(38, 34, 45, 255);
        private static readonly Color Bright = new Color32(59, 53, 67, 255);
        private static readonly Color TopLine = new Color32(143, 134, 133, 255);
        private static readonly Color Bone = new Color32(236, 230, 218, 255);
        private static readonly Color Blood = new Color32(176, 40, 47, 255);
        private static readonly List<Vector2> Points = new();

        [SerializeField, Tooltip("베인 귀퉁이의 크기")] private float cornerSize = 26f;
        [SerializeField] private float gap = 4f;
        [SerializeField] private float topWidth = 2f;
        [SerializeField, Tooltip("고른 칸에 두르는 선")] private float selectedWidth = 3f;

        private bool _isFilled;
        private bool _isEquipped;
        private bool _isSelected;

        public void Show(bool isFilled, bool isBright, bool isEquipped, bool isSelected)
        {
            _isFilled = isFilled;
            _isEquipped = isEquipped;
            _isSelected = isSelected;
            color = !isFilled ? Empty : isBright ? Bright : Filled;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float pixel = canvas != null ? 1f / canvas.scaleFactor : 1f;
            if (_isEquipped)
            {
                DrawPart(vh, rect, new Vector2(rect.xMin + cornerSize + gap, rect.yMin), -Vector2.one, color, pixel);
                DrawPart(vh, rect, new Vector2(rect.xMin + cornerSize, rect.yMin), Vector2.one, Blood, pixel);
            }
            else
            {
                Polygon.SetBox(Points, rect, 0f, 0f);
                Polygon.Fill(vh, Points, color, pixel);
            }

            if (_isFilled) DrawPart(vh, rect, new Vector2(0f, rect.yMax - topWidth), Vector2.down, TopLine, pixel);
            if (!_isSelected) return;
            DrawPart(vh, rect, new Vector2(0f, rect.yMax - selectedWidth), Vector2.down, Bone, pixel);
            DrawPart(vh, rect, new Vector2(0f, rect.yMin + selectedWidth), Vector2.up, Bone, pixel);
            DrawPart(vh, rect, new Vector2(rect.xMin + selectedWidth, 0f), Vector2.right, Bone, pixel);
            DrawPart(vh, rect, new Vector2(rect.xMax - selectedWidth, 0f), Vector2.left, Bone, pixel);
        }

        // 칸을 point에서 베고 normal의 반대쪽만 칠한다.
        private static void DrawPart(VertexHelper vh, Rect rect, Vector2 point, Vector2 normal, Color fill, float pixel)
        {
            Polygon.SetBox(Points, rect, 0f, 0f);
            Polygon.Cut(Points, point, normal);
            Polygon.Fill(vh, Points, fill, pixel);
        }
    }
}
