using LitMotion;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.PJM.Scripts.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas))]
    public sealed class CanvasFadeTarget : AbstractUI, IUIVisibilityTarget
    {
        [Header("Identity")]
        [SerializeField] private CanvasType canvasType;
        [SerializeField] private CanvasGroup mainContainerGroup;
        [SerializeField] private CanvasGroup[] detachedCanvasGroups;
        [SerializeField] private CanvasGroup[] detachedContentGroups;
        [SerializeField] private bool manageContentGroups = true;

        [Header("Initial State")]
        [SerializeField] private bool startVisible = true;

        [Header("Timeline")]
        [SerializeField] private bool fadeDuringTimeline;

        [Header("Fade In")]
        [SerializeField, Min(0f)] private float fadeInDuration = 0.25f;
        [SerializeField] private Ease fadeInEase = Ease.OutCubic;

        [Header("Fade Out")]
        [SerializeField, Min(0f)] private float fadeOutDuration = 0.2f;
        [SerializeField] private Ease fadeOutEase = Ease.InCubic;

        private MotionHandle _fadeMotion;
        private CanvasGroup[] _contentGroups;
        private bool _isVisible;
        private TimelineManager _timeline;
        private bool _timelineHidden;
        private bool _visibleBeforeTimeline;

        public CanvasType Type => canvasType;
        public bool IsVisible => _isVisible;

        private void Awake()
        {
            CacheReferences();
            SetImmediate(startVisible);
        }

        private void LateUpdate()
        {
            if (mainContainerGroup == null || detachedCanvasGroups == null) return;
            foreach (CanvasGroup group in detachedCanvasGroups)
            {
                if (group == null) continue;
                group.alpha = mainContainerGroup.alpha;
                group.interactable = mainContainerGroup.interactable;
                group.blocksRaycasts = mainContainerGroup.blocksRaycasts;
            }
        }

        private void OnEnable()
        {
            UIManager.Instance.Register(this);
            SceneManager.sceneLoaded += HandleSceneLoaded;
            if (fadeDuringTimeline)
                ConnectTimeline();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            DisconnectTimeline();
            if (_timelineHidden)
            {
                _timelineHidden = false;
                SetImmediate(_visibleBeforeTimeline);
            }
            _fadeMotion.TryCancel();
            if (UIManager.HasInstance)
                UIManager.Instance.Unregister(this);
        }

        public void SetTimelineFadeEnabled(bool enabled)
        {
            if (fadeDuringTimeline == enabled) return;
            fadeDuringTimeline = enabled;
            if (!isActiveAndEnabled) return;

            if (enabled)
                ConnectTimeline();
            else
            {
                DisconnectTimeline();
                HandleTimelineEnded();
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (fadeDuringTimeline && _timeline == null)
                ConnectTimeline();
        }

        private void ConnectTimeline()
        {
            if (_timeline != null) return;
            _timeline = FindFirstObjectByType<TimelineManager>();
            if (_timeline == null) return;

            _timeline.OnStarted += HandleTimelineStarted;
            _timeline.OnEnded += HandleTimelineEnded;
            if (_timeline.IsPlaying)
                HandleTimelineStarted();
        }

        private void DisconnectTimeline()
        {
            if (_timeline != null)
            {
                _timeline.OnStarted -= HandleTimelineStarted;
                _timeline.OnEnded -= HandleTimelineEnded;
            }
            _timeline = null;
        }

        private void HandleTimelineStarted()
        {
            if (_timelineHidden) return;
            _visibleBeforeTimeline = _isVisible;
            _timelineHidden = true;
            SetVisible(false);
        }

        private void HandleTimelineEnded()
        {
            if (!_timelineHidden) return;
            _timelineHidden = false;
            SetVisible(_visibleBeforeTimeline);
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
            if (visible)
                SetContentGroupsVisible(true);

            SetCanvasGroupInteraction(mainContainerGroup, visible);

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
                .WithOnComplete(() =>
                {
                    if (!visible)
                        SetContentGroupsVisible(false);
                })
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

            SetCanvasGroupVisible(mainContainerGroup, visible);
            SetContentGroupsVisible(visible);
        }

        private void CacheReferences()
        {
            Transform container = mainContainerGroup != null
                ? mainContainerGroup.transform
                : transform.Find("MainContainer");
            if (container != null)
            {
                mainContainerGroup = container.GetComponent<CanvasGroup>();

                if (_contentGroups == null)
                {
                    var groups = new System.Collections.Generic.List<CanvasGroup>();
                    for (int i = 0; i < container.childCount; i++)
                    {
                        Transform section = UnwrapSectionCanvas(container.GetChild(i));
                        if (section.name == "Indicator" || section.name == "Fader")
                            continue;

                        for (int j = 0; j < section.childCount; j++)
                        {
                            if (UnwrapSectionCanvas(section.GetChild(j)).TryGetComponent(out CanvasGroup group))
                                groups.Add(group);
                        }
                    }

                    if (detachedContentGroups != null)
                        groups.AddRange(detachedContentGroups);
                    _contentGroups = groups.ToArray();
                }
            }
        }

        private static Transform UnwrapSectionCanvas(Transform candidate)
        {
            if (candidate.name.EndsWith(" Canvas") && candidate.childCount == 1 &&
                candidate.TryGetComponent(out Canvas _))
                return candidate.GetChild(0);

            return candidate;
        }

        private void SetContentGroupsVisible(bool visible)
        {
            if (!manageContentGroups || _contentGroups == null)
                return;

            foreach (CanvasGroup group in _contentGroups)
            {
                if (group != null)
                    group.alpha = visible ? 1f : 0f;
            }
        }
    }
}
