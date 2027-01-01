using System;
using System.Collections.Generic;
using System.Linq;
using Member.CHJ.Scripts.UI.CommonElement;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 네모를 선 하나로 벤 한쪽. 벤 선이 네모의 가운데를 지나지 않아도 되고, 가로로도 벨 수 있다.
    [RequireComponent(typeof(CanvasRenderer))]
    public class CutPlate : MaskableGraphic, ICanvasRaycastFilter
    {
        private const float LineWidth = 2f;
        private const float GrainHeight = 1080f; // 결 한 벌의 높이
        private static readonly List<Vector2> Points = new();
        private static readonly List<Vector2> Outline = new();

        [SerializeField, Tooltip("끄면 네모 그대로")] private bool isCut = true;
        [SerializeField, Tooltip("벤 선이 지나는 자리. 네모의 가운데에서 잰다")] private Vector2 cutPoint;
        [SerializeField, Tooltip("잘려 나간 쪽의 방향")] private Vector2 cutNormal = Vector2.right;
        [SerializeField, Min(0f), Tooltip("벤 면의 두께. 0이면 없다")] private float faceWidth;
        [SerializeField] private Color faceColor = new Color32(176, 40, 47, 255);
        [SerializeField, Tooltip("윗변의 선. 투명하면 없다")] private Color topLine = Color.clear;

        [Header("벽의 결")]
        [SerializeField, Min(0f), Tooltip("결이 옅어지는 거리. 0이면 결이 없다")] private float grainDepth;
        [SerializeField, Range(0f, 1f), Tooltip("멀리에도 남는 결")] private float grainRest;
        [SerializeField, Tooltip("켜면 벤 면에서, 끄면 가장 가까운 변에서 잰다")] private bool grainFromCut;

        [Header("블록이 빠진 자리")]
        [SerializeField, Tooltip("왼쪽 위에서 잰 자리")] private Rect[] notches = Array.Empty<Rect>();
        [SerializeField, Tooltip("판 뒤의 색. 빠진 자리를 이 색으로 덮는다")] private Color backColor = new Color32(19, 17, 23, 255);

        public bool IsCut
        {
            set
            {
                isCut = value;
                SetVerticesDirty();
            }
        }

        // 잘려 나간 쪽은 눌러도 반응하지 않는다.
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!isCut) return true;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out Vector2 point)
                && Vector2.Dot(point - rectTransform.rect.center - cutPoint, cutNormal) <= 0f;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float pixel = canvas != null ? 1f / canvas.scaleFactor : 1f;
            Vector2 point = rect.center + cutPoint;
            Vector2 normal = cutNormal.normalized;

            Polygon.SetBox(Outline, rect, 0f, 0f);
            if (isCut) Polygon.Cut(Outline, point, normal);
            if (Outline.Count < 3) return;

            Polygon.Fill(vh, Outline, color, pixel);
            if (grainDepth > 0f) DrawGrain(vh, point, normal, pixel);
            if (topLine.a > 0f) DrawLine(vh, new Vector2(0f, rect.yMax - LineWidth), Vector2.down, topLine, pixel);
            if (isCut && faceWidth > 0f) DrawLine(vh, point - normal * faceWidth, -normal, faceColor, pixel);
            foreach (Rect notch in notches) DrawNotch(vh, rect, notch, pixel);
        }

        // 판에서 선 두께만큼만 남겨 칠한다.
        private static void DrawLine(VertexHelper vh, Vector2 point, Vector2 inside, Color line, float pixel)
        {
            CopyOutline();
            Polygon.Cut(Points, point, inside);
            Polygon.Fill(vh, Points, line, pixel);
        }

        private void DrawGrain(VertexHelper vh, Vector2 point, Vector2 normal, float pixel)
        {
            float left = Outline.Min(corner => corner.x);
            float right = Outline.Max(corner => corner.x);
            float bottom = Outline.Min(corner => corner.y);
            // 판이 결보다 높으면 아래로 이어 붙인다.
            for (float top = Outline.Max(corner => corner.y); top > bottom; top -= GrainHeight)
            {
                foreach (WallGrain.Block block in WallGrain.Blocks)
                {
                    var area = new Rect(left + block.Area.x, top - block.Area.yMax, block.Area.width, block.Area.height);
                    if (area.xMin >= right || area.yMax <= bottom) continue;

                    float distance = grainFromCut
                        ? Mathf.Abs(Vector2.Dot(area.center - point, normal))
                        : Polygon.GetDistance(Outline, area.center);
                    float strength = Mathf.Max(grainRest, 1f - distance / grainDepth);
                    if (strength <= 0f) continue;

                    CopyOutline();
                    Polygon.Cut(Points, new Vector2(area.xMin, 0f), Vector2.left);
                    Polygon.Cut(Points, new Vector2(area.xMax, 0f), Vector2.right);
                    Polygon.Cut(Points, new Vector2(0f, area.yMin), Vector2.down);
                    Polygon.Cut(Points, new Vector2(0f, area.yMax), Vector2.up);
                    Polygon.Fill(vh, Points, block.GetOverlay(color, strength), pixel);
                }
            }
        }

        private void DrawNotch(VertexHelper vh, Rect rect, Rect notch, float pixel)
        {
            // 판의 변에 닿은 쪽은 흐려진 가장자리까지 덮는다.
            float left = notch.xMin > 0f ? rect.xMin + notch.xMin : rect.xMin - pixel;
            float right = notch.xMax < rect.width ? rect.xMin + notch.xMax : rect.xMax + pixel;
            float top = notch.yMin > 0f ? rect.yMax - notch.yMin : rect.yMax + pixel;
            float bottom = notch.yMax < rect.height ? rect.yMax - notch.yMax : rect.yMin - pixel;
            int first = vh.currentVertCount;
            vh.AddVert(new Vector3(left, bottom), backColor, Vector4.zero);
            vh.AddVert(new Vector3(left, top), backColor, Vector4.zero);
            vh.AddVert(new Vector3(right, top), backColor, Vector4.zero);
            vh.AddVert(new Vector3(right, bottom), backColor, Vector4.zero);
            vh.AddTriangle(first, first + 1, first + 2);
            vh.AddTriangle(first + 2, first + 3, first);
        }

        private static void CopyOutline()
        {
            Points.Clear();
            Points.AddRange(Outline);
        }
    }
}
