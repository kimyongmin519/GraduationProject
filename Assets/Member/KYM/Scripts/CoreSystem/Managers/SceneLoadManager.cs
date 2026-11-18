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
            dataChannel.RaiseEvent(SaveEvents.SavePref);
            StartCoroutine(LoadSceneRoutine(scenePath, onSceneReady, cutCameraAfterLoad));
            
            return true;
        }

        private IEnumerator LoadSceneRoutine(string scenePath, Action<Scene> onSceneReady, bool cutCameraAfterLoad)
        {
            
            try
            {
                uiChannel.RaiseEvent(new FadeInEvent(FADE_DURATION));
                yield return new WaitForSecondsRealtime(FADE_DURATION);
                yield return null;

                uiChannel.RaiseEvent(new SetLoadingUIEvent(true));
                // 로딩 화면이 표시될 프레임을 확보한다.
                yield return null;
                yield return SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
                yield return null;

                onSceneReady?.Invoke(SceneManager.GetActiveScene());
                if (onSceneReady != null || cutCameraAfterLoad)
                    yield return WaitForGameplayCamera(cutCameraAfterLoad);
            }
            finally
            {
                // 로딩 화면을 걷기 전에 현재 씬의 페이드 캔버스로 화면을 덮는다.
                uiChannel.RaiseEvent(new FadeInEvent(0f));
                uiChannel.RaiseEvent(new SetLoadingUIEvent(false));
                uiChannel.RaiseEvent(new FadeOutEvent(FADE_DURATION));
                StartCoroutine(FinishTransition());
            }
        }

        private IEnumerator WaitForGameplayCamera(bool cutCameraAfterLoad)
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

            if (cutCameraAfterLoad)
            {
                // 로딩 화면을 걷기 전에 전환 결과를 출력 카메라에 반영한다.
                brain.ActiveBlend = null;
                yield return new WaitForEndOfFrame();
                yield break;
            }

            float blendDeadline = Time.unscaledTime + Mathf.Max(3f, brain.DefaultBlend.Time + 1f);
            while (brain != null && brain.IsBlending && Time.unscaledTime < blendDeadline)
                yield return new WaitForEndOfFrame();
        }

        private IEnumerator FinishTransition()
        {
            yield return new WaitForSecondsRealtime(FADE_DURATION);
            IsLoading = false;
        }
    }
}
