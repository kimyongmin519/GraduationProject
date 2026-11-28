using System;
using LitMotion;
using TMPro;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EffectSystem
{
    [DisallowMultipleComponent]
    public class RendererOpacityFade : MonoBehaviour, ITransparencyFade
    {
        [SerializeField, Min(0f)] private float fadeDuration = 0.3f;
        [SerializeField] private Ease fadeEase = Ease.InOutSine;

        private static readonly int OpacityHash = Shader.PropertyToID("_Opacity");
        private Renderer[] _renderers;
        private TMP_Text[] _texts;
        private MaterialPropertyBlock _propertyBlock;
        private MotionHandle _fadeMotion;
        
        public float Opacity { get; private set; }
        public bool InitialActive { get; private set; }
        protected virtual float InitialOpacity => 0f;

        private void Awake() => Initialize();

        protected void Initialize()
        {
            if (_propertyBlock != null) return;

            _renderers = GetComponentsInChildren<Renderer>(true);
            _texts = GetComponentsInChildren<TMP_Text>(true); //텍스트는 머티리얼 대신 텍스트 자체의 오퍼시티를 줄여야하기 때문에.
            _propertyBlock = new MaterialPropertyBlock();
            InitialActive = gameObject.activeSelf;
            SetOpacity(InitialOpacity);
        }

        public void SetOpacityImmediate(float opacity)
        {
            Initialize();
            _fadeMotion.TryCancel();
            SetOpacity(opacity);
        }

        public void FadeTo(float opacity, Action onComplete = null)
        {
            FadeTo(opacity, fadeDuration, onComplete);
        }

        public void FadeTo(float opacity, float duration, Action onComplete = null)
        {
            Initialize();
            _fadeMotion.TryCancel();
            opacity = Mathf.Clamp01(opacity);

            if (duration <= 0f)
            {
                SetOpacity(opacity);
                onComplete?.Invoke();
                return;
            }

            _fadeMotion = LMotion.Create(Opacity, opacity, duration)
                .WithEase(fadeEase)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(() =>
                {
                    _fadeMotion = default;
                    onComplete?.Invoke();
                })
                .Bind(SetOpacity);
        }

        private void SetOpacity(float opacity)
        {
            Opacity = Mathf.Clamp01(opacity);
            foreach (TMP_Text text in _texts)
                text.alpha = Opacity;

            foreach (Renderer target in _renderers)
            {
                target.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetFloat(OpacityHash, Opacity);
                target.SetPropertyBlock(_propertyBlock);
            }
        }

        private void OnDisable()
        {
            _fadeMotion.TryCancel();
            if (_propertyBlock != null) SetOpacity(0f);
        }

        private void OnDestroy() => _fadeMotion.TryCancel();
    }
}
