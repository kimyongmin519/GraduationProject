using DG.Tweening;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [DisallowMultipleComponent]
    public class CombatBarrier : MonoBehaviour
    {
        private static readonly int OpacityHash = Shader.PropertyToID("_Opacity");
        private MaterialPropertyBlock _propertyBlock;
        private Renderer _renderer;
        private Tween _fadeTween;
        private float _opacity;

        public bool InitialActive { get; private set; }

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
            _renderer = GetComponentInChildren<Renderer>();
            InitialActive = gameObject.activeSelf;
            _opacity = InitialActive ? 1f : 0f;
        }

        public void Fade(bool visible, float duration)
        {
            KillTween();
            
            if (!gameObject.activeSelf)
                SetOpacity(0f);

            if (visible)
                gameObject.SetActive(true);

            _fadeTween = DOTween.To(() => _opacity, SetOpacity, visible ? 1f : 0f, duration)
                .SetEase(Ease.InOutSine)
                .OnComplete(() =>
                {
                    _fadeTween = null;
                    if (!visible) gameObject.SetActive(false);
                });
        }

        public void Restore(float duration)
        {
            Fade(InitialActive, duration);
        }

        private void SetOpacity(float value)
        {
            _opacity = value;
            _renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(OpacityHash, value);
            _renderer.SetPropertyBlock(_propertyBlock);
        }

        private void KillTween()
        {
            _fadeTween?.Kill();
            _fadeTween = null;
        }

        private void OnDisable() => KillTween();
        private void OnDestroy() => KillTween();
    }
}
