using System.Collections;
using UnityEngine;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;

namespace Member.KYM.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFade : MonoBehaviour
    {
        [UnityEngine.Serialization.FormerlySerializedAs("sceneLoadChannel")]
        [SerializeField] private GameEventChannelSO uiChannel;

        private CanvasGroup _canvasGroup;
        private int _fadeVersion;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (uiChannel == null) return;

            uiChannel.AddListener<FadeInEvent>(HandleFadeIn);
            uiChannel.AddListener<FadeOutEvent>(HandleFadeOut);
        }

        private void OnDisable()
        {
            _fadeVersion++;
            if (uiChannel == null) return;

            uiChannel.RemoveListener<FadeInEvent>(HandleFadeIn);
            uiChannel.RemoveListener<FadeOutEvent>(HandleFadeOut);
        }

        private void HandleFadeIn(FadeInEvent evt) => StartCoroutine(FadeTo(1f, evt.Duration, evt.OnCovered));

        private void HandleFadeOut(FadeOutEvent evt) => StartCoroutine(Reveal(evt.Duration));
        public IEnumerator Cover(float duration) => FadeTo(1f, duration);

        public IEnumerator Reveal(float duration) => FadeTo(0f, duration);

        private IEnumerator FadeTo(float targetAlpha, float duration, System.Action onCompleted = null)
        {
            int fadeVersion = ++_fadeVersion;
            float startAlpha = _canvasGroup.alpha;

            float startTime = Time.unscaledTime;
            for (float elapsed = 0f; elapsed < duration; elapsed = Time.unscaledTime - startTime)
            {
                if (fadeVersion != _fadeVersion) yield break;

                _canvasGroup.alpha = Mathf.SmoothStep(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            if (fadeVersion != _fadeVersion) yield break;

            _canvasGroup.alpha = targetAlpha;
            onCompleted?.Invoke();
        }
    }
}
