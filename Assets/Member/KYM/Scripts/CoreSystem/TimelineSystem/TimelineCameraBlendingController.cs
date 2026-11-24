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
            // Timeline이 카메라 제어를 반환한 뒤 게임 카메라를 현재 추적 위치로 맞춘다.
            yield return new WaitForEndOfFrame();
            if (brain != null)
            {
                if (brain.ActiveVirtualCamera is CinemachineVirtualCameraBase activeCamera)
                {
                    activeCamera.PreviousStateIsValid = false;
                    activeCamera.InternalUpdateCameraState(brain.DefaultWorldUp, -1f);
                }

                brain.ActiveBlend = null;
                yield return new WaitForEndOfFrame();
            }

            uiChannel.RaiseEvent(SceneLoadEvents.FadeOut.InitData(revealDuration));
            _returnRoutine = null;
        }
    }
}
