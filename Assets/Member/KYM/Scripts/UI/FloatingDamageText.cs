using System;
using GGMLib.ObjectPool.Runtime;
using LitMotion;
using LitMotion.Extensions;
using TMPro;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [RequireComponent(typeof(TextMeshPro))]
    public class FloatingDamageText : AbstractMonoPoolable
    {
        [Header("표시 연출")]
        [SerializeField, Min(0.01f)] private float duration = 0.8f;
        [SerializeField, Min(0f)] private float riseHeight = 0.8f;
        [SerializeField, Min(0f)] private float horizontalSpread = 0.15f;
        [SerializeField, Range(0f, 0.99f)] private float fadeStartRatio = 0.3f;

        [Header("가로 펀치 스케일")]
        [SerializeField, Range(0f, 0.95f)] private float punchStrength = 0.35f;
        [SerializeField, Min(0.01f)] private float punchDuration = 0.25f;
        [SerializeField, Min(1)] private int punchVibrato = 2;

        [Header("데미지 구분")]
        [SerializeField] private Color normalColor = Color.white;

        [SerializeField] private Color playerColor = Color.red;

        private TextMeshPro _text;
        private Camera _camera;
        private Vector3 _baseScale;
        private MotionHandle _punchMotion;
        private Vector3 _startPosition;
        private float _elapsed;
        private float _startAlpha;
        private bool _isPlaying;

        public event Action<FloatingDamageText> OnDisplayEnd;

        private void Awake()
        {
            _text = GetComponent<TextMeshPro>();
            _baseScale = transform.localScale;
        }

        public void Play(Vector3 position, float damageAmount, bool isPlayer)
        {
            _camera = Camera.main;
            Vector3 right = _camera != null ? _camera.transform.right : Vector3.right;
            _startPosition = position + right * UnityEngine.Random.Range(-horizontalSpread, horizontalSpread);
            transform.position = _startPosition;
            transform.localScale = _baseScale;
            if (_camera != null) transform.rotation = _camera.transform.rotation;

            Color color = isPlayer ? normalColor : playerColor;
            _text.text = damageAmount.ToString("0.#");
            _text.color = color;
            _startAlpha = color.a;
            _elapsed = 0f;
            _isPlaying = true;
            PlayPunchScale();
        }

        private void LateUpdate()
        {
            if (!_isPlaying) return;

            _elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(_elapsed / duration);
            float rise = 1f - (1f - progress) * (1f - progress);
            transform.position = _startPosition + Vector3.up * (riseHeight * rise);
            if (_camera != null) transform.rotation = _camera.transform.rotation;
            _text.alpha = _startAlpha * (1f - Mathf.InverseLerp(fadeStartRatio, 1f, progress));

            if (progress < 1f) return;

            _isPlaying = false;
            OnDisplayEnd?.Invoke(this);
        }

        private void PlayPunchScale()
        {
            _punchMotion.TryCancel();
            _punchMotion = LMotion.Punch.Create(
                    _baseScale.x,
                    _baseScale.x * punchStrength,
                    Mathf.Min(punchDuration, duration))
                .WithFrequency(punchVibrato)
                .BindToLocalScaleX(transform);
        }

        public override void ResetItem()
        {
            _punchMotion.TryCancel();
            _isPlaying = false;
            _elapsed = 0f;
            transform.localScale = _baseScale;
            _text.text = string.Empty;
            _text.alpha = 1f;
        }

        private void OnDisable()
        {
            _punchMotion.TryCancel();
            _isPlaying = false;
            transform.localScale = _baseScale;
            OnDisplayEnd = null;
        }
    }
}
