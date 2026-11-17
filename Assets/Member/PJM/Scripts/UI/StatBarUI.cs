using LitMotion;
using LitMotion.Extensions;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI
{
    public class StatBarUI : MonoBehaviour
    {
        [SerializeField] private ActorSubStatSO stat;
        [SerializeField] private ActorStatModule statModule;
        [SerializeField] private Image fill;
        [SerializeField] private Image lag;

        [SerializeField] private float defaultWidth = 100f;
        [SerializeField] private float changeDuration = 1f;
        [SerializeField] private float minDuration = 0.1f;

        private ActorSubStatSO _stat;
        private RectTransform _rT;
        private MotionHandle _lagMotion;
        private MotionHandle _fillMotion;

        private float FillRatio => _stat.MaxValue > 0f
            ? Mathf.Clamp01(_stat.CurrentValue / _stat.MaxValue)
            : 0f;

        private float TargetWidth => defaultWidth + _stat.MaxValue / 2;

        private void Awake()
        {
            _rT = GetComponent<RectTransform>();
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
            _rT.sizeDelta = new Vector2(TargetWidth, _rT.sizeDelta.y);
            fill.fillAmount = FillRatio;
            lag.fillAmount = fill.fillAmount;
        }

        private void OnDisable()
        {
            _lagMotion.TryCancel();
            _fillMotion.TryCancel();

            if (_stat == null)
                return;

            _stat.OnValueChanged -= UpdateUI;
            _stat.OnMaxValueChanged -= RefreshUISize;
        }
        
        private void UpdateUI(ActorSubStatSO subStat, float currentValue, float prevValue)
        {
            _lagMotion.TryCancel();
            fill.fillAmount = FillRatio;
            float duration = Mathf.Max(minDuration,
                Mathf.Abs(fill.fillAmount - lag.fillAmount) * changeDuration);

            _lagMotion = LMotion.Create(lag.fillAmount, fill.fillAmount, duration)
                .WithEase(Ease.InCubic)
                .BindToFillAmount(lag);
        }
        
        private void RefreshUISize(ActorSubStatSO subStat, float currentValue, float prevValue)
        {
            _fillMotion.TryCancel();
            float targetWidth = TargetWidth;
            float duration = 0.5f;
            
            _fillMotion = LMotion.Create(_rT.sizeDelta.x, targetWidth, duration)
                .WithEase(Ease.OutCubic)
                .BindToSizeDeltaX(_rT);
            UpdateUI(subStat, _stat.CurrentValue, _stat.CurrentValue);
        }
    }
}
