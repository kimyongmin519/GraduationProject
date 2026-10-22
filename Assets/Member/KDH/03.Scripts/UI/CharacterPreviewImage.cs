using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.UI
{
    [RequireComponent(typeof(RawImage))]
    public class CharacterPreviewImage : MonoBehaviour, IDragHandler
    {
        public CharacterView viewPrefab;
        public Vector3 spawnPosition = new Vector3(-9999f, 0f, 0f);

        private CharacterView _view;
        private RenderTexture renderTexture;
        private RawImage rawImage;
        private RectTransform rect;
        private Canvas canvas;

        private void Awake()
        {
            rawImage = GetComponent<RawImage>();
            rect = GetComponent<RectTransform>();
            canvas = GetComponentInParent<Canvas>();

            _view = Instantiate(viewPrefab, spawnPosition, Quaternion.identity);
            Camera.main.cullingMask &= ~(1 << _view.gameObject.layer);

            CreateTexture();
        }

        private void OnEnable()
        {
            _view.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            if (_view != null)
                _view.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_view != null)
                Destroy(_view.gameObject);

            if (renderTexture != null)
                renderTexture.Release();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_view == null)
                return;

            CreateTexture();
        }

        private void CreateTexture()
        {
            Vector2 size = rect.rect.size * canvas.scaleFactor;
            int width = Mathf.Max(64, Mathf.CeilToInt(size.x));
            int height = Mathf.Max(64, Mathf.CeilToInt(size.y));

            if (renderTexture != null && renderTexture.width == width && renderTexture.height == height)
                return;

            if (renderTexture != null)
                renderTexture.Release();

            renderTexture = new RenderTexture(width, height, 16, RenderTextureFormat.ARGB32); //새로운 랜더러 텍스쳐를 하나 만드ㄴ다
            renderTexture.antiAliasing = 4;

            _view.previewCamera.targetTexture = renderTexture;
            rawImage.texture = renderTexture;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _view.Rotate(eventData.delta.x);
        }
    }
}
