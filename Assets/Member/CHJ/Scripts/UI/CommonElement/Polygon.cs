using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 볼록한 도형을 베고 칠한다. 점은 시계 방향으로 넣는다.
    public static class Polygon
    {
        private const float MaxCorner = 3f;
        private static readonly List<Vector2> Buffer = new();

        // 좌우 변이 기운 네모. lean은 1 내려갈 때 오른쪽으로 가는 거리
        public static void SetBox(List<Vector2> points, Rect rect, float leftLean, float rightLean)
        {
            float left = leftLean * rect.height / 2f;
            float right = rightLean * rect.height / 2f;
            points.Clear();
            points.Add(new Vector2(rect.xMin - left, rect.yMax));
            points.Add(new Vector2(rect.xMax - right, rect.yMax));
            points.Add(new Vector2(rect.xMax + right, rect.yMin));
            points.Add(new Vector2(rect.xMin + left, rect.yMin));
        }

        // point를 지나는 선으로 베고 normal의 반대쪽만 남긴다.
        public static void Cut(List<Vector2> points, Vector2 point, Vector2 normal)
        {
            Buffer.Clear();
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Count];
                float aSide = Vector2.Dot(a - point, normal);
                float bSide = Vector2.Dot(b - point, normal);
                if (aSide <= 0f) AddPoint(a);
                if (aSide * bSide < 0f) AddPoint(Vector2.Lerp(a, b, aSide / (aSide - bSide)));
            }
            points.Clear();
            points.AddRange(Buffer);
        }

        public static void Move(List<Vector2> points, Vector2 offset)
        {
            for (int i = 0; i < points.Count; i++) points[i] += offset;
        }

        // 가장 가까운 변까지의 거리
        public static float GetDistance(List<Vector2> points, Vector2 point)
        {
            float nearest = float.MaxValue;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 edge = points[(i + 1) % points.Count] - a;
                float t = Mathf.Clamp01(Vector2.Dot(point - a, edge) / edge.sqrMagnitude);
                nearest = Mathf.Min(nearest, Vector2.Distance(point, a + edge * t));
            }
            return nearest;
        }

        // expand만큼 키워서 칠한다. pixel은 화면 1픽셀의 크기이고, 변을 그만큼 흐려 계단을 없앤다.
        public static void Fill(VertexHelper vh, List<Vector2> points, Color color, float pixel, float expand = 0f)
        {
            if (points.Count < 3) return;
            float inner = expand - Mathf.Min(pixel / 2f, GetThickness(points));
            float outer = expand + pixel / 2f;
            Color clear = new(color.r, color.g, color.b, 0f);

            int first = vh.currentVertCount;
            int count = points.Count;
            for (int i = 0; i < count; i++)
            {
                Vector2 corner = GetCorner(points[(i + count - 1) % count], points[i], points[(i + 1) % count]);
                vh.AddVert(points[i] + corner * inner, color, Vector4.zero);
                vh.AddVert(points[i] + corner * outer, clear, Vector4.zero);
            }
            for (int i = 0; i < count; i++)
            {
                int a = first + i * 2;
                int b = first + (i + 1) % count * 2;
                if (i > 0 && i < count - 1) vh.AddTriangle(first, a, b);
                vh.AddTriangle(a, a + 1, b + 1);
                vh.AddTriangle(a, b + 1, b);
            }
        }

        // 두 변을 바깥으로 1만큼 옮겼을 때 모서리가 움직이는 거리
        private static Vector2 GetCorner(Vector2 before, Vector2 point, Vector2 after)
        {
            Vector2 a = -Vector2.Perpendicular(before - point).normalized;
            Vector2 b = Vector2.Perpendicular(after - point).normalized;
            Vector2 corner = (a + b) / Mathf.Max(0.01f, 1f + Vector2.Dot(a, b));
            return Vector2.ClampMagnitude(corner, MaxCorner);
        }

        // 안쪽으로 이만큼 줄여도 뒤집히지 않는다.
        private static float GetThickness(List<Vector2> points)
        {
            float area = 0f;
            float length = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Count];
                area += (b.x - a.x) * (b.y + a.y) / 2f;
                length += Vector2.Distance(a, b);
            }
            return length > 0f ? Mathf.Abs(area) / length : 0f;
        }

        private static void AddPoint(Vector2 point)
        {
            if (Buffer.Count == 0 || (Buffer[^1] - point).sqrMagnitude > 0.0001f) Buffer.Add(point);
        }
    }
}
