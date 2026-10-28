using UnityEngine;

namespace Member.PJM.Scripts.UI
{
    public class SwapperSorter : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float baseInset;
        [SerializeField, Range(1, 5)] private int insetMultByVtxCnt;

        private RectTransform _rectTransform;

        private RectTransform RectTransform => _rectTransform != null ? _rectTransform : _rectTransform = (RectTransform)transform;

        public void Sort(int vertexCount, float rotationDegrees)
        {
            if (vertexCount < 3)
                return;
            
            int childCount = transform.childCount;
            if (childCount == 0)
                return;

            Rect rect = RectTransform.rect;
            float radius = Mathf.Max(0f, Mathf.Min(rect.width, rect.height) * 0.5f - baseInset - baseInset * insetMultByVtxCnt / vertexCount);
            float step = 360f / vertexCount;

            int sortableCount = Mathf.Min(childCount, vertexCount);
            for (int i = 0; i < childCount; ++i)
            {
                Transform childTransform = transform.GetChild(i); 

                if (i < sortableCount)
                {
                    if (childTransform is RectTransform child)
                    {
                        float angle = (rotationDegrees - i * step) * Mathf.Deg2Rad;
                        Vector2 position = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                        
                        child.gameObject.SetActive(true);
                        child.anchorMin = child.anchorMax = new Vector2(0.5f, 0.5f);
                        child.pivot = new Vector2(0.5f, 0.5f);
                        child.anchoredPosition = position;
                    }
                }
                else
                {
                    childTransform.gameObject.SetActive(false);
                }
            }
        }
    }
}
