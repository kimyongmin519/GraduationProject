using System.Collections;
using Member.KYM.Scripts.UI;
using Reflex.Attributes;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public class TimelineCameraBlendingController : MonoBehaviour
    {
        [SerializeField] private ScreenFade screenFade;
        [SerializeField] private CinemachineBrain brain;
        [SerializeField, Min(0f)] private float revealDuration = 0.35f;
        [SerializeField]private TimelineManager timelineManager;
        
        private Coroutine _returnRoutine;

        public void BeginReturnFade()
        {
            if (!timelineManager.IsPlaying || _returnRoutine != null) return;

            _returnRoutine = StartCoroutine(ReturnToGameplay());
        }

        private IEnumerator ReturnToGameplay()
        {
            while (timelineManager.IsPlaying)
                yield return null;

            // Timeline 종료가 실제 카메라 출력에 반영될 때까지 기다린다.
            do
            {
                yield return new WaitForEndOfFrame();
            }
            while (brain.IsBlending);

            yield return screenFade.Reveal(revealDuration);
            _returnRoutine = null;
        }
    }
}
