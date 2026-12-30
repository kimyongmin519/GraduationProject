using System;
using System.Collections;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Managers
{
    public class SceneLoadManager : MonoBehaviour
    {
        private const float FADE_DURATION = 0.75f;
        
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO dataChannel;

        public static SceneLoadManager Instance { get; private set; }
        public bool IsLoading { get; private set; }
        public bool HasSceneReadyCallback { get; private set; }

        private void OnEnable()
        {
            if (Instance == this)
                uiChannel.AddListener<SceneLoadRequestEvent>(HandleSceneLoadRequest);
        }

        private void OnDisable()
        {
            if (Instance == this)
                uiChannel.RemoveListener<SceneLoadRequestEvent>(HandleSceneLoadRequest);
        }

        private void HandleSceneLoadRequest(SceneLoadRequestEvent evt)
        {
            LoadScene(evt.ScenePath, evt.OnSceneReady, evt.CutCameraAfterLoad);
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private IEnumerator Start()
        {
            if (Instance != this || IsLoading) yield break;

            uiChannel.RaiseEvent(SceneLoadEvents.FadeIn.InitData(0f));
            // 저장 복원과 시작 위치 배치가 끝난 뒤 카메라 위치를 맞춘다.
            yield return null;
            if (IsLoading) yield break;

            yield return SnapGameplayCamera();
            if (IsLoading) yield break;

            uiChannel.RaiseEvent(SceneLoadEvents.FadeOut.InitData(FADE_DURATION));
        }

        public bool LoadScene(string scenePath, Action<Scene> onSceneReady = null, bool cutCameraAfterLoad = false)
        {
            if (IsLoading)
                return false;

            if (!Application.CanStreamedLevelBeLoaded(scenePath))
            {
                Debug.LogError($"불러올 수 없는 씬입니다. {scenePath}", this);
                return false;
            }

            IsLoading = true;
            HasSceneReadyCallback = onSceneReady != null;
            dataChannel.RaiseEvent(SaveEvents.SavePref);
            StartCoroutine(LoadSceneRoutine(scenePath, onSceneReady, cutCameraAfterLoad));
            
            return true;
        }

        private IEnumerator LoadSceneRoutine(string scenePath, Action<Scene> onSceneReady, bool cutCameraAfterLoad)
        {
            
            try
            {
                uiChannel.RaiseEvent(SceneLoadEvents.FadeIn.InitData(FADE_DURATION));
                yield return new WaitForSecondsRealtime(FADE_DURATION);
                yield return null;

                yield return SetLoadingUIVisible(true);
                // 로딩 화면이 표시될 프레임을 확보한다.
                yield return null;
                yield return SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
                yield return null;

                onSceneReady?.Invoke(SceneManager.GetActiveScene());
                if (onSceneReady != null || cutCameraAfterLoad)
                    yield return SnapGameplayCamera();
            }
            finally
            {
                StartCoroutine(FinishTransition());
            }
        }

        private IEnumerator SnapGameplayCamera()
        {
            // 텔레포트 이후 물리 트리거와 카메라 갱신이 한 번씩 실행되기를 기다린다.
            Physics.SyncTransforms();
            float fixedTime = Time.fixedTime;
            float fixedDeadline = Time.unscaledTime + 0.25f;
            while (Time.fixedTime == fixedTime && Time.unscaledTime < fixedDeadline)
                yield return null;

            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            Camera outputCamera = Camera.main;
            if (outputCamera == null || !outputCamera.TryGetComponent(out CinemachineBrain brain))
                yield break;

            if (brain.ActiveVirtualCamera is CinemachineVirtualCameraBase activeCamera)
            {
                // 이전 위치의 댐핑을 버리고 현재 추적 대상 기준으로 카메라를 계산한다.
                activeCamera.PreviousStateIsValid = false;
                activeCamera.InternalUpdateCameraState(brain.DefaultWorldUp, -1f);
            }

            brain.ActiveBlend = null;
            // 계산한 카메라 상태가 실제 출력에 반영된 뒤 화면을 보여준다.
            yield return new WaitForEndOfFrame();
        }

        private IEnumerator FinishTransition()
        {
            uiChannel.RaiseEvent(SceneLoadEvents.FadeIn.InitData(0f));
            yield return SetLoadingUIVisible(false);
            uiChannel.RaiseEvent(SceneLoadEvents.FadeOut.InitData(FADE_DURATION));
            yield return new WaitForSecondsRealtime(FADE_DURATION);
            IsLoading = false;
            HasSceneReadyCallback = false;
        }

        private IEnumerator SetLoadingUIVisible(bool visible)
        {
            bool completed = false;
            var request = SceneLoadEvents.SetLoadingUI.InitData(visible, () => completed = true);
            uiChannel.RaiseEvent(request);
            if (request.IsHandled)
                yield return new WaitUntil(() => completed);
        }
    }
}
