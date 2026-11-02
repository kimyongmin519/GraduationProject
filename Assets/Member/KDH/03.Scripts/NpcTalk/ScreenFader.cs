using System.Collections;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class ScreenFader : MonoBehaviour
    {
        public CanvasGroup canvasGroup;

        private void Awake()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(true);
        }
        
        public IEnumerator Fade(float alpha, float time)
        {
            float start = canvasGroup.alpha;
            float t = 0f;

            while (t < time)
            {
                t += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(start, alpha, t / time);
                yield return null;
            }

            canvasGroup.alpha = alpha;
        }
    }
}
