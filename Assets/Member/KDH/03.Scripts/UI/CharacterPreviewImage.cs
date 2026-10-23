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

        private void Awake()
        {
            _view = Instantiate(viewPrefab, spawnPosition, Quaternion.identity);
            Camera.main.cullingMask &= ~(1 << _view.gameObject.layer);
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
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _view.Rotate(eventData.delta.x);
        }
    }
}
