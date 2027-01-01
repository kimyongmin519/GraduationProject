using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 벤 판. 기울인 변은 벤 면이라 따로 켜지 않으면 선을 긋지 않는다.
    [RequireComponent(typeof(CanvasRenderer))]
    public class Plate : MaskableGraphic, ICanvasRaycastFilter
    {
        private enum Side { Top, Right, Bottom, Left }

        // 변에서 블록이 빠진 자리
        [Serializable]
        private struct Notch
        {
            public Side side;
            [Tooltip("위아래 변은 왼쪽, 좌우 변은 위에서 잰 자리")] public float start;
            public float length;
            public float depth;
        }

        // 빠진 자리가 있을 때 이보다 짧은 변에는 선을 긋지 않는다.
        private const float MinLine = 42f;
        private static readonly List<Vector2> Points = new();
        private static readonly List<Vector2> Outline = new();
        private static readonly List<Rect> Pieces = new();

        [SerializeField, Tooltip("왼쪽 변이 1 내려갈 때 오른쪽으로 가는 거리")] private float leftLean;
        [SerializeField, Tooltip("오른쪽 변이 1 내려갈 때 오른쪽으로 가는 거리")] private float rightLean;
        [SerializeField, Min(0f)] private float lineWidth = 2f;
        [SerializeField] private Color topLine = new Color32(143, 134, 133, 255);
        [SerializeField, Tooltip("윗변 말고 나머지 변")] private Color sideLine = new Color32(90, 82, 96, 255);
        [SerializeField, Tooltip("기울인 변에도 선을 긋는다")] private bool lineOnCut;

        [Header("벽의 결")]
        [SerializeField, Min(0f), Tooltip("결이 안쪽으로 옅어지는 거리. 0이면 결이 없다")] private float grainDepth;
        [SerializeField, Range(0f, 1f), Tooltip("안쪽에 남는 결")] private float grainRest = 0.12f;

        [SerializeField, Tooltip("블록이 빠진 자리. 기울지 않은 판에만 쓴다")] private Notch[] notches = Array.Empty<Notch>();

        // 네 변의 선을 한 번에 바꾼다.
        public void SetLine(Color line, float width)
        {
            topLine = sideLine = line;
            lineWidth = width;
            SetVerticesDirty();
        }

        // 윗변만 남긴다.
        public void SetTopLine(Color line)
        {
            topLine = line;
            sideLine = Color.clear;
            SetVerticesDirty();
        }

        // 기울인 판은 네모 밖이나 옆 판의 자리를 눌러도 반응하지 않는다.
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out Vector2 point)) return false;
            Rect rect = rectTransform.rect;
            float down = rect.center.y - point.y;
            return point.y >= rect.yMin && point.y <= rect.yMax
                && point.x >= rect.xMin + leftLean * down && point.x <= rect.xMax + rightLean * down;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float pixel = canvas != null ? 1f / canvas.scaleFactor : 1f;
            if (notches.Length > 0)
            {
                FillAround(vh, rect, rect, color);
                if (grainDepth > 0f) DrawGrain(vh, rect, pixel);
                if (lineWidth > 0f) DrawNotchedLines(vh, rect);
                return;
            }

            Polygon.SetBox(Points, rect, leftLean, rightLean);
            Polygon.Fill(vh, Points, color, pixel);
            if (grainDepth > 0f) DrawGrain(vh, rect, pixel);
            if (lineWidth <= 0f) return;

            if (leftLean == 0f || lineOnCut) DrawSide(vh, rect, rect.xMin, leftLean, 1f, pixel);
            if (rightLean == 0f || lineOnCut) DrawSide(vh, rect, rect.xMax, rightLean, -1f, pixel);
            DrawLine(vh, rect, new Vector2(0f, rect.yMin + lineWidth), Vector2.up, sideLine, pixel);
            DrawLine(vh, rect, new Vector2(0f, rect.yMax - lineWidth), Vector2.down, topLine, pixel);
        }

        // 좌우 변. inside는 안쪽이 오른쪽이면 1, 왼쪽이면 -1
        private void DrawSide(VertexHelper vh, Rect rect, float x, float lean, float inside, float pixel)
        {
            Vector2 normal = new Vector2(1f, lean).normalized * inside;
            DrawLine(vh, rect, new Vector2(x, rect.center.y) + normal * lineWidth, normal, sideLine, pixel);
        }

        // 판에서 선 두께만큼만 남겨 칠한다.
        private void DrawLine(VertexHelper vh, Rect rect, Vector2 point, Vector2 inside, Color line, float pixel)
        {
            if (line.a <= 0f) return;
            Polygon.SetBox(Points, rect, leftLean, rightLean);
            Polygon.Cut(Points, point, inside);
            Polygon.Fill(vh, Points, line, pixel);
        }

        // 가장자리일수록 결이 진하고, 글자가 놓이는 안쪽은 고르다.
        private void DrawGrain(VertexHelper vh, Rect rect, float pixel)
        {
            Polygon.SetBox(Outline, rect, leftLean, rightLean);
            float left = Mathf.Min(Outline[0].x, Outline[3].x);
            float right = Mathf.Max(Outline[1].x, Outline[2].x);
            foreach (WallGrain.Block block in WallGrain.Blocks)
            {
                if (block.Area.y >= rect.height) break;
                for (float x = left + block.Area.x; x < right; x += WallGrain.Length)
                    DrawBlock(vh, rect, block, x, pixel);
            }
        }

        private void DrawBlock(VertexHelper vh, Rect rect, WallGrain.Block block, float x, float pixel)
        {
            var area = new Rect(x, rect.yMax - block.Area.yMax, block.Area.width, block.Area.height);
            float strength = Mathf.Max(grainRest, 1f - Polygon.GetDistance(Outline, area.center) / grainDepth);
            Color overlay = block.GetOverlay(color, strength);
            if (notches.Length > 0)
            {
                area.xMax = Mathf.Min(area.xMax, rect.xMax);
                area.yMin = Mathf.Max(area.yMin, rect.yMin);
                FillAround(vh, rect, area, overlay);
                return;
            }

            Points.Clear();
            Points.AddRange(Outline);
            Polygon.Cut(Points, new Vector2(area.xMin, 0f), Vector2.left);
            Polygon.Cut(Points, new Vector2(area.xMax, 0f), Vector2.right);
            Polygon.Cut(Points, new Vector2(0f, area.yMin), Vector2.down);
            Polygon.Cut(Points, new Vector2(0f, area.yMax), Vector2.up);
            Polygon.Fill(vh, Points, overlay, pixel);
        }

        private void DrawNotchedLines(VertexHelper vh, Rect rect)
        {
            FillAround(vh, rect, new Rect(rect.xMin, rect.yMin, lineWidth, rect.height), sideLine, MinLine);
            FillAround(vh, rect, new Rect(rect.xMax - lineWidth, rect.yMin, lineWidth, rect.height), sideLine, MinLine);
            FillAround(vh, rect, new Rect(rect.xMin, rect.yMin, rect.width, lineWidth), sideLine, MinLine);
            FillAround(vh, rect, new Rect(rect.xMin, rect.yMax - lineWidth, rect.width, lineWidth), topLine, MinLine);
        }

        // 빠진 자리를 피해 area를 칠한다. 남은 조각이 minLength보다 짧으면 칠하지 않는다.
        private void FillAround(VertexHelper vh, Rect rect, Rect area, Color fill, float minLength = 0f)
        {
            Pieces.Clear();
            Pieces.Add(area);
            foreach (Notch notch in notches)
            {
                Rect hole = GetHole(rect, notch);
                for (int i = Pieces.Count - 1; i >= 0; i--)
                {
                    Rect piece = Pieces[i];
                    if (!piece.Overlaps(hole)) continue;
                    Pieces.RemoveAt(i);
                    AddPiece(piece.xMin, piece.yMin, hole.xMin, piece.yMax);
                    AddPiece(hole.xMax, piece.yMin, piece.xMax, piece.yMax);
                    float left = Mathf.Max(piece.xMin, hole.xMin);
                    float right = Mathf.Min(piece.xMax, hole.xMax);
                    AddPiece(left, piece.yMin, right, hole.yMin);
                    AddPiece(left, hole.yMax, right, piece.yMax);
                }
            }

            foreach (Rect piece in Pieces)
            {
                if (Mathf.Max(piece.width, piece.height) < minLength) continue;
                int first = vh.currentVertCount;
                vh.AddVert(new Vector3(piece.xMin, piece.yMin), fill, Vector4.zero);
                vh.AddVert(new Vector3(piece.xMin, piece.yMax), fill, Vector4.zero);
                vh.AddVert(new Vector3(piece.xMax, piece.yMax), fill, Vector4.zero);
                vh.AddVert(new Vector3(piece.xMax, piece.yMin), fill, Vector4.zero);
                vh.AddTriangle(first, first + 1, first + 2);
                vh.AddTriangle(first + 2, first + 3, first);
            }
        }

        private static void AddPiece(float left, float bottom, float right, float top)
        {
            if (right > left && top > bottom) Pieces.Add(Rect.MinMaxRect(left, bottom, right, top));
        }

        private static Rect GetHole(Rect rect, Notch notch) => notch.side switch
        {
            Side.Top => new Rect(rect.xMin + notch.start, rect.yMax - notch.depth, notch.length, notch.depth),
            Side.Bottom => new Rect(rect.xMin + notch.start, rect.yMin, notch.length, notch.depth),
            Side.Left => new Rect(rect.xMin, rect.yMax - notch.start - notch.length, notch.depth, notch.length),
            _ => new Rect(rect.xMax - notch.depth, rect.yMax - notch.start - notch.length, notch.depth, notch.length)
        };
    }
}
