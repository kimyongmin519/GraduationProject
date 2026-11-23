using TMPro;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public class RepeatingDotsText : MonoBehaviour
    {
        [Tooltip("점 반복 효과를 재생할 시간입니다.")]
        [SerializeField, Min(0f)] private float duration = 3f;
        [Tooltip("점 개수가 바뀌는 간격입니다.")]
        [SerializeField, Min(0.01f)] private float interval = 0.3f;
        [SerializeField, Min(1)] private int maxDots = 3;

        private TMP_Text _text;
        private string _originalText;
        private float _elapsed;
        private int _dotCount;
        private bool _playing;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }

        private void OnEnable() => Play();

        public void Play()
        {
            Stop();
            _originalText = _text.text;
            _elapsed = 0f;
            _playing = duration > 0f;
            _dotCount = 0;
            if (_playing) UpdateDots();
        }

        private void Update()
        {
            if (!_playing) return;

            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed >= duration)
            {
                Stop();
                return;
            }

            UpdateDots();
        }

        private void UpdateDots()
        {
            int count = Mathf.FloorToInt(_elapsed / Mathf.Max(0.01f, interval)) % Mathf.Max(1, maxDots) + 1;
            if (count == _dotCount) return;

            _dotCount = count;
            _text.text = _originalText + new string('.', count);
        }

        public void Stop()
        {
            if (!_playing) return;

            _playing = false;
            _text.text = _originalText;
        }

        private void OnDisable() => Stop();
    }
}
