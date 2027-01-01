using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Dialogue
{
    // 대사를 두르는 얇은 선. 오른쪽을 한 번 베어 뒤 조각이 조금 내려앉아 있다.
    [RequireComponent(typeof(CanvasRenderer))]
    public class DialogueFrame : MaskableGraphic
    {
        [SerializeField] private float lineWidth = 2f;
        [SerializeField] private Color shadow = new(0f, 0f, 0f, 0.5f);

        [Header("벤 자리")]
        [SerializeField, Tooltip("뒤 조각의 너비")] private float backWidth = 84f;
        [SerializeField, Tooltip("뒤 조각이 내려앉은 거리")] private float drop = 10f;
        [SerializeField] private float gap = 10f;
        [SerializeField, Tooltip("벤 면이 1 내려갈 때 오른쪽으로 가는 거리")] private float lean = 0.25f;

        [Header("흐려지는 왼쪽 끝")]
        [SerializeField, Tooltip("아랫선이 왼쪽으로 더 나가는 거리")] private float overhang = 130f;
        [SerializeField] private float bottomFade = 320f;
        [SerializeField, Tooltip("이름이 없을 때 윗선")] private float topFade = 160f;
        [SerializeField, Tooltip("이름과 윗선 사이")] private float nameSpace = 20f;

        private float _nameWidth;

        public void SetNameWidth(float width)
        {
            _nameWidth = width;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Draw(vh, new Vector2(lineWidth, -lineWidth), shadow);
            Draw(vh, Vector2.zero, color);
        }

        private void Draw(VertexHelper vh, Vector2 offset, Color line)
        {
            Rect rect = GetPixelAdjustedRect();
            rect.position += offset;
            float cut = rect.xMax - backWidth;
            float slant = lean * rect.height / 2f;

            float frontTop = cut - slant - gap / 2f;
            if (_nameWidth > 0f) AddRow(vh, rect.xMin + _nameWidth + nameSpace, frontTop, rect.yMax, 0f, line);
            else AddRow(vh, rect.xMin - topFade * 0.375f, frontTop, rect.yMax, topFade, line);
            AddRow(vh, rect.xMin - overhang, cut + slant - gap / 2f, rect.yMin, bottomFade, line);

            float half = lineWidth / 2f;
            AddRow(vh, cut - slant + gap / 2f, rect.xMax + half, rect.yMax - drop, 0f, line);
            AddRow(vh, cut + slant + gap / 2f, rect.xMax + half, rect.yMin - drop, 0f, line);
            AddQuad(vh, rect.xMax - half, rect.xMax + half, rect.yMin - drop + half, rect.yMax - drop - half, line, line);
        }

        // 왼쪽 끝에서 fade만큼 점점 또렷해지는 가로선
        private void AddRow(VertexHelper vh, float left, float right, float y, float fade, Color line)
        {
            float half = lineWidth / 2f;
            if (fade > 0f)
            {
                AddQuad(vh, left, left + fade, y - half, y + half, new Color(line.r, line.g, line.b, 0f), line);
                left += fade;
            }
            AddQuad(vh, left, right, y - half, y + half, line, line);
        }

        private static void AddQuad(VertexHelper vh, float left, float right, float bottom, float top, Color leftColor, Color rightColor)
        {
            int first = vh.currentVertCount;
            vh.AddVert(new Vector3(left, bottom), leftColor, Vector4.zero);
            vh.AddVert(new Vector3(left, top), leftColor, Vector4.zero);
            vh.AddVert(new Vector3(right, top), rightColor, Vector4.zero);
            vh.AddVert(new Vector3(right, bottom), rightColor, Vector4.zero);
            vh.AddTriangle(first, first + 1, first + 2);
            vh.AddTriangle(first + 2, first + 3, first);
        }
    }
}
