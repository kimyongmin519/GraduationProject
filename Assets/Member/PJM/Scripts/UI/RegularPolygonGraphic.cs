using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI
{
    /// <summary>
    /// RectTransform 안에 정다각형을 그리는 uGUI Graphic입니다.
    /// VertexCount를 변경하거나 SetVertexCount를 호출하면 메쉬를 즉시 다시 만듭니다.
    /// </summary>
    [AddComponentMenu("UI/Regular Polygon Graphic")]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RegularPolygonGraphic : MaskableGraphic
    {
        [field: SerializeField] public SwapperSorter SwapperSorter { get; private set; }
        
        [SerializeField, Min(3)] private int vertexCount = 6;
        [SerializeField, Range(-180f, 180f)] private float rotationDegrees = 90f;
        
        [ContextMenu("Try Child Sort")]
        public void TrySort()
        {
            if (SwapperSorter != null)
                SwapperSorter.Sort(vertexCount, rotationDegrees);
        }
        
        public int VertexCount
        {
            get => vertexCount;
            set => SetVertexCount(value);
        }

        /// <summary>정다각형 꼭짓점 수를 설정합니다. 3 미만은 삼각형으로 제한됩니다.</summary>
        public void SetVertexCount(int count)
        {
            int clampedCount = Mathf.Max(3, count);
            if (vertexCount == clampedCount)
                return;

            vertexCount = clampedCount;
            SetVerticesDirty();
            TrySort();
        }

        public void SetRotation(float degrees)
        {
            if (Mathf.Approximately(rotationDegrees, degrees))
                return;

            rotationDegrees = degrees;
            SetVerticesDirty();
            TrySort();
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();

            Rect rect = GetPixelAdjustedRect();
            Vector2 center = rect.center;
            float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
            if (radius <= 0f)
                return;

            // 가운데 정점 하나와 외곽 정점들로 triangle fan을 구성합니다.
            vertexHelper.AddVert(center, color, new Vector2(0.5f, 0.5f));

            float angleStep = 360f / vertexCount;
            for (int i = 0; i < vertexCount; i++)
            {
                float angle = (rotationDegrees + angleStep * i) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 position = center + direction * radius;
                Vector2 uv = direction * 0.5f + Vector2.one * 0.5f;
                vertexHelper.AddVert(position, color, uv);
            }

            for (int i = 0; i < vertexCount; i++)
            {
                int next = i == vertexCount - 1 ? 1 : i + 2;
                vertexHelper.AddTriangle(0, i + 1, next);
            }
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            SetVerticesDirty();
            TrySort();
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            
            int max = SwapperSorter.transform.childCount;
            vertexCount = Mathf.Clamp(vertexCount, 3, max);
            
            SetVerticesDirty();
            TrySort();
            
        }
    }
}
