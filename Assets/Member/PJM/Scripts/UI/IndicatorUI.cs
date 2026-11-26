using LitMotion;
using LitMotion.Extensions;
using TMPro;
using UnityEngine;

namespace Member.PJM.Scripts.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class IndicatorUI : MonoBehaviour
    {
        [System.Serializable]
        private struct IndicatorEaseSettings
        {
            public Ease Enter;
            public Ease Exit;
            public IndicatorEaseSettings(Ease enter, Ease exit) { Enter = enter; Exit = exit; }
        }
        [Header("Targets")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform visualRoot;
        [SerializeField] private TMP_Text enemyText;
        [SerializeField] private TMP_Text greatEnemyText;
        [SerializeField] private TMP_Text regionText;
        [SerializeField] private TMP_Text bonfireText;
        [SerializeField] private TMP_Text youDiedText;
        [SerializeField] private RectTransform regionLine;

        [Header("Region Line")]
        [Min(0f)] [SerializeField] private float regionLineHorizontalPadding = 40f;

        [Header("Motion")]
        [Min(0.01f)] [SerializeField] private float enterDuration = 0.35f;
        [Min(0f)] [SerializeField] private float visibleDuration = 1.6f;
        [Min(0.01f)] [SerializeField] private float exitDuration = 0.45f;
        [Range(0.5f, 1f)] [SerializeField] private float hiddenScale = 0.94f;
        [Range(1f, 1.2f)] [SerializeField] private float exitScale = 1.03f;
        [SerializeField] private Ease enterEase = Ease.OutCubic;
        [SerializeField] private Ease exitEase = Ease.InCubic;

        [Header("Per Indicator Easing")]
        [SerializeField] private IndicatorEaseSettings enemyFelledEase = new(Ease.OutCubic, Ease.InCubic);
        [SerializeField] private IndicatorEaseSettings greatEnemyFelledEase = new(Ease.OutBack, Ease.InCubic);
        [SerializeField] private IndicatorEaseSettings regionFoundEase = new(Ease.OutCubic, Ease.InCubic);
        [SerializeField] private IndicatorEaseSettings bonfireLitEase = new(Ease.OutBack, Ease.InCubic);
        [SerializeField] private IndicatorEaseSettings youDiedEase = new(Ease.OutCubic, Ease.InCubic);

        private MotionHandle _fadeMotion;
        private MotionHandle _scaleMotion;
        private MotionHandle _holdMotion;
        private float _holdProgress;
        private IndicatorType _activeType;
        private RectTransform _activeVisualRoot;

        private void Reset()
        {
            CacheReferences();
            HideImmediate();
        }

        private void Awake()
        {
            CacheReferences();
            HideImmediate();
        }

        private void OnEnable()
        {
            IndicatorEvents.Requested += Show;
        }

        private void OnDisable()
        {
            IndicatorEvents.Requested -= Show;
            CancelMotions();
            HideImmediate();
        }

        public void Show(IndicatorRequest request)
        {
            TMP_Text targetText = GetText(request.Type);
            if (targetText == null)
            {
                Debug.LogWarning($"Indicator text for {request.Type} is not assigned.", this);
                return;
            }

            CancelMotions();
            ResetVisualScales();
            _activeType = request.Type;
            bool isRegion = request.Type == IndicatorType.RegionFound;
            visualRoot.gameObject.SetActive(!isRegion);
            _activeVisualRoot = isRegion ? regionText.rectTransform : visualRoot;
            SetActiveText(targetText);

            if (!string.IsNullOrWhiteSpace(request.OverrideText))
                targetText.text = request.OverrideText;

            UpdateRegionLine(isRegion);

            IndicatorEaseSettings easing = GetEasing(request.Type);

            canvasGroup.alpha = 0f;
            _activeVisualRoot.localScale = Vector3.one * hiddenScale;

            _fadeMotion = LMotion.Create(0f, 1f, enterDuration)
                .WithEase(easing.Enter)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(StartHold)
                .Bind(canvasGroup, static (alpha, group) => group.alpha = alpha);

            _scaleMotion = LMotion.Create(hiddenScale, 1f, enterDuration)
                .WithEase(easing.Enter)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .BindToLocalScaleXYZ(_activeVisualRoot);
        }

        public void Show(IndicatorType type, string overrideText = null)
        {
            Show(new IndicatorRequest(type, overrideText));
        }

        private void StartHold()
        {
            _holdProgress = 0f;
            _holdMotion = LMotion.Create(0f, 1f, Mathf.Max(visibleDuration, 0.001f))
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(PlayExit)
                .Bind(this, static (value, indicator) => indicator._holdProgress = value);
        }

        private void PlayExit()
        {
            _fadeMotion = LMotion.Create(canvasGroup.alpha, 0f, exitDuration)
                .WithEase(GetEasing(_activeType).Exit)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(HideImmediate)
                .Bind(canvasGroup, static (alpha, group) => group.alpha = alpha);

            _scaleMotion = LMotion.Create(_activeVisualRoot.localScale.x, exitScale, exitDuration)
                .WithEase(GetEasing(_activeType).Exit)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .BindToLocalScaleXYZ(_activeVisualRoot);
        }

        private TMP_Text GetText(IndicatorType type)
        {
            return type switch
            {
                IndicatorType.EnemyFelled => enemyText,
                IndicatorType.GreatEnemyFelled => greatEnemyText,
                IndicatorType.RegionFound => regionText,
                IndicatorType.BonfireLit => bonfireText,
                IndicatorType.YouDied => youDiedText,
                _ => null
            };
        }

        private IndicatorEaseSettings GetEasing(IndicatorType type) => type switch
        {
            IndicatorType.EnemyFelled => enemyFelledEase,
            IndicatorType.GreatEnemyFelled => greatEnemyFelledEase,
            IndicatorType.RegionFound => regionFoundEase,
            IndicatorType.BonfireLit => bonfireLitEase,
            IndicatorType.YouDied => youDiedEase,
            _ => new IndicatorEaseSettings(enterEase, exitEase)
        };

        private void SetActiveText(TMP_Text targetText)
        {
            SetTextActive(enemyText, enemyText == targetText);
            SetTextActive(greatEnemyText, greatEnemyText == targetText);
            SetTextActive(regionText, regionText == targetText);
            SetTextActive(bonfireText, bonfireText == targetText);
            SetTextActive(youDiedText, youDiedText == targetText);
        }

        private void HideImmediate()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }

            SetTextActive(enemyText, false);
            SetTextActive(greatEnemyText, false);
            SetTextActive(regionText, false);
            SetTextActive(bonfireText, false);
            SetTextActive(youDiedText, false);
            SetRegionLineActive(false);

            ResetVisualScales();
            _activeVisualRoot = null;
        }

        private void ResetVisualScales()
        {
            if (visualRoot != null) visualRoot.localScale = Vector3.one;
            if (regionText != null) regionText.rectTransform.localScale = Vector3.one;
        }

        private static void SetTextActive(TMP_Text text, bool active)
        {
            if (text != null)
                text.gameObject.SetActive(active);
        }

        private void CancelMotions()
        {
            _fadeMotion.TryCancel();
            _scaleMotion.TryCancel();
            _holdMotion.TryCancel();
        }

        private void CacheReferences()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (visualRoot == null)
                visualRoot = transform.Find("BG") as RectTransform;

            enemyText ??= FindText("BG/EnemyText");
            greatEnemyText ??= FindText("BG/GreatEnemyText");
            regionText ??= FindText("RegionText");
            bonfireText ??= FindText("BG/BonfireText");
            youDiedText ??= FindText("BG/YouDiedText");

            if (regionLine == null)
                regionLine = transform.Find("RegionText/Line") as RectTransform;
        }

        private void UpdateRegionLine(bool visible)
        {
            SetRegionLineActive(visible);
            if (!visible || regionLine == null || regionText == null)
                return;

            regionText.ForceMeshUpdate();
            float width = regionText.preferredWidth + regionLineHorizontalPadding;
            regionLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }

        private void SetRegionLineActive(bool active)
        {
            if (regionLine != null)
                regionLine.gameObject.SetActive(active);
        }

        private TMP_Text FindText(string path)
        {
            Transform target = transform.Find(path);
            return target != null ? target.GetComponent<TMP_Text>() : null;
        }

#if UNITY_EDITOR
        [ContextMenu("Test/Enemy Felled")]
        private void TestEnemyFelled() => Show(IndicatorType.EnemyFelled);

        [ContextMenu("Test/Great Enemy Felled")]
        private void TestGreatEnemyFelled() => Show(IndicatorType.GreatEnemyFelled);

        [ContextMenu("Test/Region Found")]
        private void TestRegionFound() => Show(IndicatorType.RegionFound, "Limgrave");

        [ContextMenu("Test/Bonfire Lit")]
        private void TestBonfireLit() => Show(IndicatorType.BonfireLit);

        [ContextMenu("Test/You Died")]
        private void TestYouDied() => Show(IndicatorType.YouDied);
#endif
    }
}
