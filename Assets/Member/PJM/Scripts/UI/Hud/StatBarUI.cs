using LitMotion;
using LitMotion.Extensions;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI.Hud
{
    public class StatBarUI : AbstractUI
    {
        [SerializeField] private ActorSubStatSO stat;
        [SerializeField] private ActorStatModule statModule;
        [SerializeField] private Image fill;
        [SerializeField] private Image lag;
        [SerializeField] private TMP_Text valueText;
        [SerializeField, Min(0f)] private float valueTextFadeDuration = 0.5f;
        [SerializeField] private Ease valueTextFadeEase = Ease.Linear;

        [SerializeField] private float defaultWidth = 100f;
        [SerializeField] private float changeDuration = 1f;
        [SerializeField] private float minDuration = 0.1f;

        private ActorSubStatSO _stat;
        private RectTransform _rT;
        private MotionHandle _lagMotion;
        private MotionHandle _fillMotion;
        private MotionHandle _valueTextMotion;
        private float _valueTextVisibleAlpha;
        private bool _valueTextVisibleRequested;
        private bool _hasWidthOverride;
        private float _widthOverride;

        private float FillRatio => _stat.MaxValue > 0f
            ? Mathf.Clamp01(_stat.CurrentValue / _stat.MaxValue)
            : 0f;

        private float TargetWidth => defaultWidth + _stat.MaxValue / 2;

        private void Awake()
        {
            _rT = GetComponent<RectTransform>();
            if (valueText != null) _valueTextVisibleAlpha = valueText.alpha;
            SetValueTextVisible(false, true);
        }
        
        private void Start()
        {
            _stat = statModule.GetSubStat(stat);
            SubscribeAndRefresh();
        }

        private void OnEnable()
        {
            if (_stat != null)
                SubscribeAndRefresh();
        }

        private void SubscribeAndRefresh()
        {
            _stat.OnValueChanged += UpdateUI;
            _stat.OnMaxValueChanged += RefreshUISize;
            _lagMotion.TryCancel();
            _fillMotion.TryCancel();
            _rT.sizeDelta = new Vector2(_hasWidthOverride ? _widthOverride : TargetWidth, _rT.sizeDelta.y);
            fill.fillAmount = FillRatio;
            lag.fillAmount = fill.fillAmount;
            RefreshValueText();
        }

        private void OnDisable()
        {
            SetValueTextVisible(false, true);
            _lagMotion.TryCancel();
            _fillMotion.TryCancel();

            if (_stat == null)
                return;

            _stat.OnValueChanged -= UpdateUI;
            _stat.OnMaxValueChanged -= RefreshUISize;
        }
        
        private void UpdateUI(ActorSubStatSO subStat, float currentValue, float prevValue)
        {
            Debug.Log(currentValue);
            RefreshValueText();
            _lagMotion.TryCancel();
            fill.fillAmount = FillRatio;
            
            if (fill.fillAmount > lag.fillAmount)
            {
                lag.fillAmount = fill.fillAmount;
                return;
            }
            
            float duration = Mathf.Max(minDuration,
                Mathf.Abs(fill.fillAmount - lag.fillAmount) * changeDuration);
            
            _lagMotion = LMotion.Create(lag.fillAmount, fill.fillAmount, duration)
                .WithEase(Ease.InCubic)
                .BindToFillAmount(lag);
        }
        
        private void RefreshUISize(ActorSubStatSO subStat, float currentValue, float prevValue)
        {
            if (_hasWidthOverride)
            {
                UpdateUI(subStat, _stat.CurrentValue, _stat.CurrentValue);
                return;
            }

            _fillMotion.TryCancel();
            float targetWidth = TargetWidth;
            float duration = 0.5f;
            
            _fillMotion = LMotion.Create(_rT.sizeDelta.x, targetWidth, duration)
                .WithEase(Ease.OutCubic)
                .BindToSizeDeltaX(_rT);
            UpdateUI(subStat, _stat.CurrentValue, _stat.CurrentValue);
        }

        public void SetWidthOverride(bool toggle, float width, float duration, Ease ease)
        {
            if (_rT == null) _rT = GetComponent<RectTransform>();
            _hasWidthOverride = toggle;
            _widthOverride = Mathf.Max(0f, width);
            _fillMotion.TryCancel();
            float targetWidth = toggle ? _widthOverride : (_stat != null ? TargetWidth : _rT.sizeDelta.x);
            if (duration <= 0f)
            {
                _rT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
                return;
            }

            _fillMotion = LMotion.Create(_rT.sizeDelta.x, targetWidth, duration)
                .WithEase(ease)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .BindToSizeDeltaX(_rT);
        }

        public void SetValueTextVisible(bool visible, bool immediate = false)
        {
            if (valueText == null) return;
            if (!immediate && _valueTextVisibleRequested == visible) return;
            _valueTextVisibleRequested = visible;
            _valueTextMotion.TryCancel();
            if (visible) RefreshValueText();
            if (visible && !valueText.gameObject.activeSelf)
            {
                valueText.alpha = 0f;
                valueText.gameObject.SetActive(true);
            }

            float target = visible ? _valueTextVisibleAlpha : 0f;
            if (immediate || valueTextFadeDuration <= 0f || !isActiveAndEnabled)
            {
                valueText.alpha = target;
                if (!visible) valueText.gameObject.SetActive(false);
                return;
            }

            _valueTextMotion = LMotion.Create(valueText.alpha, target, valueTextFadeDuration)
                .WithEase(valueTextFadeEase)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(() =>
                {
                    if (!_valueTextVisibleRequested && valueText != null)
                        valueText.gameObject.SetActive(false);
                })
                .Bind(valueText, static (alpha, text) => text.alpha = alpha);
        }

        private void RefreshValueText()
        {
            if (valueText != null && _stat != null)
                valueText.text = $"{_stat.CurrentValue:0.##}/{_stat.MaxValue:0.##}";
        }
    }
}
