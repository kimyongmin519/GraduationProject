using GGMLib.EventSystem;
using LitMotion;
using LitMotion.Extensions;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    public class LockOnUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO playerChannel;
        [SerializeField] private GameObject markerRoot;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

        [Header("락온 표시 애니메이션")]
        [SerializeField, Min(1f)] private float startScale = 1.8f;
        [SerializeField, Min(0.01f)] private float scaleDuration = 0.18f;
        [SerializeField] private Ease scaleEase = Ease.OutCubic;

        private Agent _target;
        private Camera _camera;
        private Vector3 _baseScale;
        private MotionHandle _scaleMotion;

        private void Awake()
        {
            _camera = Camera.main;
            _baseScale = markerRoot.transform.localScale;
        }

        private void OnEnable()
        {
            markerRoot.SetActive(false);
            playerChannel.AddListener<PlayerLockOnChangedEvent>(HandleLockOnChanged);
        }

        private void OnDisable()
        {
            playerChannel.RemoveListener<PlayerLockOnChangedEvent>(HandleLockOnChanged);
            _scaleMotion.TryCancel();
            markerRoot.transform.localScale = _baseScale;
            _target = null;
            markerRoot.SetActive(false);
        }

        private void HandleLockOnChanged(PlayerLockOnChangedEvent evt)
        {
            _scaleMotion.TryCancel();
            _target = evt.Target;

            if (_target == null)
            {
                markerRoot.SetActive(false);
                markerRoot.transform.localScale = _baseScale;
                return;
            }

            Vector3 enlargedScale = _baseScale * startScale;
            markerRoot.transform.localScale = enlargedScale;
            markerRoot.SetActive(true);

            _scaleMotion = LMotion.Create(enlargedScale, _baseScale, scaleDuration)
                .WithEase(scaleEase)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .BindToLocalScale(markerRoot.transform);
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                markerRoot.SetActive(false);
                return;
            }

            Vector3 worldPosition = _target.transform.position + targetOffset;
            Vector3 screenPosition = _camera.WorldToScreenPoint(worldPosition);
            bool visible = screenPosition.z > 0f
                && screenPosition.x >= 0f && screenPosition.x <= Screen.width
                && screenPosition.y >= 0f && screenPosition.y <= Screen.height;

            markerRoot.SetActive(visible);
            if (visible)
                markerRoot.transform.position = screenPosition;
        }
    }
}
