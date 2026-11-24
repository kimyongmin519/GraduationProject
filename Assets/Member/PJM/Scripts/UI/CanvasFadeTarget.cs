using LitMotion;
using UnityEngine;

namespace Member.PJM.Scripts.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas))]
    public sealed class CanvasFadeTarget : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private CanvasType canvasType;
        [SerializeField] private CanvasGroup mainContainerGroup;

        [Header("Initial State")]
        [SerializeField] private bool startVisible = true;

        [Header("Fade In")]
        [SerializeField, Min(0f)] private float fadeInDuration = 0.25f;
        [SerializeField] private Ease fadeInEase = Ease.OutCubic;

        [Header("Fade Out")]
        [SerializeField, Min(0f)] private float fadeOutDuration = 0.2f;
        [SerializeField] private Ease fadeOutEase = Ease.InCubic;

        private MotionHandle _fadeMotion;
        private bool _isVisible;

        public CanvasType Type => canvasType;
        public bool IsVisible => _isVisible;

        private void Awake()
        {
            CacheReferences();
            SetImmediate(startVisible);
        }

        private void OnEnable()
        {
            CanvasFadeManager.Instance.Register(this);
        }

        private void OnDisable()
        {
            _fadeMotion.TryCancel();
            if (CanvasFadeManager.HasInstance)
                CanvasFadeManager.Instance.Unregister(this);
        }

        private void OnValidate()
        {
            fadeInDuration = Mathf.Max(0f, fadeInDuration);
            fadeOutDuration = Mathf.Max(0f, fadeOutDuration);
            CacheReferences();
        }

        public void SetVisible(bool visible, bool immediate = false)
        {
            CacheReferences();
            if (mainContainerGroup == null)
            {
                Debug.LogWarning($"{name}의 MainContainer CanvasGroup을 찾을 수 없습니다.", this);
                return;
            }

            _fadeMotion.TryCancel();
            _isVisible = visible;
            mainContainerGroup.interactable = visible;
            mainContainerGroup.blocksRaycasts = visible;

            float duration = visible ? fadeInDuration : fadeOutDuration;
            if (immediate || duration <= 0f)
            {
                SetImmediate(visible);
                return;
            }

            Ease ease = visible ? fadeInEase : fadeOutEase;
            _fadeMotion = LMotion.Create(
                    mainContainerGroup.alpha,
                    visible ? 1f : 0f,
                    duration)
                .WithEase(ease)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(mainContainerGroup, static (alpha, group) => group.alpha = alpha);
        }

        public void Toggle(bool immediate = false) => SetVisible(!_isVisible, immediate);

        public void SetImmediate(bool visible)
        {
            CacheReferences();
            _fadeMotion.TryCancel();
            _isVisible = visible;

            if (mainContainerGroup == null)
                return;

            mainContainerGroup.alpha = visible ? 1f : 0f;
            mainContainerGroup.interactable = visible;
            mainContainerGroup.blocksRaycasts = visible;
        }

        private void CacheReferences()
        {
            if (mainContainerGroup != null)
                return;

            Transform container = transform.Find("MainContainer");
            if (container != null)
                mainContainerGroup = container.GetComponent<CanvasGroup>();
        }
    }
}
