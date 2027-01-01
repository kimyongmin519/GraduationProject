using LitMotion;
using Member.CHJ.Scripts.UI.CommonElement;
using TMPro;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Hud
{
    // 스탯 하나의 막대와 숫자. 값은 부모가 넘겨준다.
    public class StatBar : MonoBehaviour
    {
        // 달리기처럼 조금씩 줄어드는 것에는 잔상을 남기지 않는다.
        private const float MinLagLoss = 0.01f;

        [SerializeField] private CutBar bar;
        [SerializeField] private TMP_Text valueText;
        [SerializeField, Tooltip("최댓값이 0일 때의 길이")] private float baseWidth = 200f;
        [SerializeField, Tooltip("최댓값 1마다 길어지는 길이")] private float widthPerValue = 0.5f;
        [SerializeField, Min(0f)] private float widthDuration = 0.5f;
        [SerializeField, Min(0f), Tooltip("줄어든 뒤 잔상이 기다리는 시간")] private float lagDelay = 0.4f;
        [SerializeField, Min(0.01f), Tooltip("잔상이 1초에 따라가는 양. 1이면 막대 전체")] private float lagSpeed = 0.8f;

        private float _current;
        private float _max;
        private bool _isSet;
        private float _lag;
        private float _lagWait;
        private MotionHandle _width;

        // 다시 열릴 때는 연출 없이 지금 값부터 보여준다.
        private void OnDisable()
        {
            _isSet = false;
            _width.TryCancel();
        }

        private void Update()
        {
            if (_lag <= _current) return;
            _lagWait -= Time.unscaledDeltaTime;
            if (_lagWait <= 0f) SetLag(Mathf.MoveTowards(_lag, _current, _max * lagSpeed * Time.unscaledDeltaTime));
        }

        public void Set(float current, float max)
        {
            if (_isSet && current == _current && max == _max) return;

            bool isLost = _isSet && _current - current >= max * MinLagLoss;
            bool isLagging = _isSet && _lag > _current;
            bool isResized = !_isSet || max != _max;
            bar.Value = max > 0f ? current / max : 0f;
            valueText.SetText("{0}<color=#cdc4b9>/{1}</color>", Mathf.Ceil(current), Mathf.Round(max));

            if (isResized) Resize(baseWidth + max * widthPerValue);
            // 이어서 맞으면 잔상이 그대로 남아 있다가 한꺼번에 줄어든다.
            float lag = isLagging ? _lag : isLost ? _current : current;
            if (isLost) _lagWait = lagDelay;

            _current = current;
            _max = max;
            _isSet = true;
            SetLag(Mathf.Max(lag, current));
        }

        private void SetLag(float lag)
        {
            _lag = lag;
            bar.Lag = _max > 0f ? lag / _max : 0f;
        }

        private void Resize(float width)
        {
            _width.TryCancel();
            RectTransform rect = bar.rectTransform;
            if (!_isSet)
            {
                rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
                return;
            }

            _width = LMotion.Create(rect.sizeDelta.x, width, widthDuration)
                .WithEase(Ease.OutCubic)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(rect, static (x, target) => target.sizeDelta = new Vector2(x, target.sizeDelta.y));
        }
    }
}
