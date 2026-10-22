using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.UI
{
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
