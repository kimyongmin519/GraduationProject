using System.Collections;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFade : MonoBehaviour
    {
        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        public IEnumerator Reveal(float duration)
        {
            float startAlpha = _canvasGroup.alpha;

            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                _canvasGroup.alpha = Mathf.SmoothStep(startAlpha, 0f, elapsed / duration);
                yield return null;
            }

            _canvasGroup.alpha = 0f;
        }
    }
}
