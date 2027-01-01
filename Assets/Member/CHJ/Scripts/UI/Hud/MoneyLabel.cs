using LitMotion;
using TMPro;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Hud
{
    // 돈 숫자. 얻은 양을 위에 잠깐 보여준 뒤 합친다.
    public class MoneyLabel : MonoBehaviour
    {
        private const float FadeIn = 0.12f;
        private const float MergeStart = 1.2f;
        private const float MergeEnd = 1.7f;
        private const float FadeOutStart = 1.7f;
        private const float End = 2f;

        [SerializeField] private TMP_Text total;
        [SerializeField, Tooltip("얻은 양")] private TMP_Text gain;

        private int _money;
        private int _from;
        private int _shown;
        private bool _isSet;
        private MotionHandle _motion;

        private void OnDisable()
        {
            _isSet = false;
            _motion.TryCancel();
        }

        public void Set(int money)
        {
            if (_isSet && money == _money) return;

            bool isGained = _isSet && money > _money;
            bool isShowing = _motion.IsActive();
            _motion.TryCancel();
            _money = money;
            _isSet = true;
            if (!isGained)
            {
                ShowTotal(money);
                gain.alpha = 0f;
                return;
            }

            // 동전이 이어서 들어오면 얻은 양에 더해 보여준다.
            _from = _shown;
            gain.text = $"+{money - _from:N0}";
            float start = isShowing ? FadeIn : 0f;
            _motion = LMotion.Create(start, End, End - start)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(this, static (time, label) => label.Evaluate(time));
        }

        private void Evaluate(float time)
        {
            gain.alpha = Mathf.Clamp01(Mathf.Min(time / FadeIn, (End - time) / (End - FadeOutStart)));
            float merged = Mathf.InverseLerp(MergeStart, MergeEnd, time);
            ShowTotal(Mathf.RoundToInt(Mathf.Lerp(_from, _money, merged)));
        }

        private void ShowTotal(int money)
        {
            _shown = money;
            total.text = money.ToString("N0");
        }
    }
}
