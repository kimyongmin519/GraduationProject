using System;
using System.Collections;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class LoadingUIController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private ScreenFade loadingPanelFade;
        [SerializeField, Min(0f)] private float panelFadeInDuration = 0.5f;
        [SerializeField, Min(0f)] private float panelFadeOutDuration = 0.5f;

        private static LoadingUIController _instance;
        private CanvasGroup _canvasGroup;
        private RepeatingDotsText[] _dots;
        private Coroutine _panelRoutine;
        private Action _onCompleted;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            transform.SetParent(null, false);
            DontDestroyOnLoad(gameObject);
            _canvasGroup = GetComponent<CanvasGroup>();
            _dots = GetComponentsInChildren<RepeatingDotsText>(true);
            foreach (Animator animator in GetComponentsInChildren<Animator>(true))
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            SetVisible(false);
        }

        private void OnEnable()
        {
            if (_instance != this) return;
            uiChannel.AddListener<SetLoadingUIEvent>(HandleSetLoadingUI);
        }

        private void OnDisable()
        {
            if (_instance != this) return;
            uiChannel.RemoveListener<SetLoadingUIEvent>(HandleSetLoadingUI);
            CancelPanelFade();
            SetVisible(false);
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        private void HandleSetLoadingUI(SetLoadingUIEvent evt)
        {
            bool visible = evt.Visible;
            Action onCompleted = evt.OnCompleted;
            evt.IsHandled = true;
            CancelPanelFade();
            _onCompleted = onCompleted;
            _panelRoutine = StartCoroutine(FadePanel(visible));
        }

        private IEnumerator FadePanel(bool visible)
        {
            if (visible)
            {
                if (loadingPanelFade != null)
                    yield return loadingPanelFade.Reveal(0f);
                SetVisible(true);
                foreach (RepeatingDotsText dots in _dots)
                    dots.Play();
                if (loadingPanelFade != null)
                    yield return loadingPanelFade.Cover(panelFadeInDuration);
            }
            else
            {
                if (loadingPanelFade != null)
                    yield return loadingPanelFade.Reveal(panelFadeOutDuration);
                foreach (RepeatingDotsText dots in _dots)
                    dots.Stop();
                SetVisible(false);
            }

            _panelRoutine = null;
            Action onCompleted = _onCompleted;
            _onCompleted = null;
            onCompleted?.Invoke();
        }

        private void CancelPanelFade()
        {
            if (_panelRoutine != null)
                StopCoroutine(_panelRoutine);
            _panelRoutine = null;
            Action onCompleted = _onCompleted;
            _onCompleted = null;
            onCompleted?.Invoke();
        }

        private void SetVisible(bool visible)
        {
            _canvasGroup.alpha = visible ? 1f : 0f;
            _canvasGroup.blocksRaycasts = visible;
        }
    }
}
