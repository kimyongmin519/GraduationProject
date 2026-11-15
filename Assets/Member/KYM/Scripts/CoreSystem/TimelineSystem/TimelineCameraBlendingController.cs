using System.Collections;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public class TimelineCameraBlendingController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private CinemachineBrain brain;
        [SerializeField, Min(0f)] private float revealDuration = 0.35f;
        
        private Coroutine _returnRoutine;

        private void OnEnable() => uiChannel.AddListener<TimelineReturnFadeRequestEvent>(HandleReturnFadeRequest);

        private void OnDisable()
        {
            uiChannel.RemoveListener<TimelineReturnFadeRequestEvent>(HandleReturnFadeRequest);
            if (_returnRoutine == null) return;

            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }

        private void HandleReturnFadeRequest(TimelineReturnFadeRequestEvent evt) => BeginReturnFade();

        public void BeginReturnFade()
        {
            if (_returnRoutine != null) return;

            _returnRoutine = StartCoroutine(ReturnToGameplay());
        }

        private IEnumerator ReturnToGameplay()
        {
            // Timeline 종료가 실제 카메라 출력에 반영될 때까지 기다린다.
            do
            {
                yield return new WaitForEndOfFrame();
            }
            while (brain != null && brain.IsBlending);

            uiChannel.RaiseEvent(new FadeOutEvent(revealDuration));
            _returnRoutine = null;
        }
    }
}
