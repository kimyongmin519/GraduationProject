using UnityEngine;
using UnityEngine.UI;

namespace Script.UI
{
    // 그리드 칸 크기를 패널 너비에 맞게 자동으로 맞춰줌 (정사각형)
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridCellFitter : MonoBehaviour
    {
        public int columns = 3;

        private GridLayoutGroup grid;
        private RectTransform rect;

        private void Awake()
        {
            grid = GetComponent<GridLayoutGroup>();
            rect = GetComponent<RectTransform>();
        }

        private void Start()
        {
            Fit();
        }

        // 화면 크기 바뀌면 다시 맞춤
        private void OnRectTransformDimensionsChange()
        {
            if (grid == null)
                return;

            Fit();
        }

        private void Fit()
        {
            float width = rect.rect.width - grid.padding.left - grid.padding.right - grid.spacing.x * (columns - 1);
            float size = width / columns;

            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            grid.cellSize = new Vector2(size, size);
        }
    }
}
