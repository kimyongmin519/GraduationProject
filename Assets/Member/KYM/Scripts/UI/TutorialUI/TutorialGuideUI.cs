using System.Collections;
using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using LitMotion;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using TMPro;
using UnityEngine;

namespace Member.KYM.Scripts.UI.TutorialUI
{
    public class TutorialGuideUI : MonoBehaviour
    {
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private RectTransform guidePanel;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Transform objectiveRoot;
        [SerializeField] private TutorialObjectiveUI objectivePrefab;

        [Header("튜토리얼 사운드")]
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO panelOpenSound;
        [SerializeField] private SoundClipSO objectiveCountSound;
        [SerializeField] private SoundClipSO objectiveCompleteSound;

        [Header("패널 전환")]
        [Tooltip("모든 목표 완료 후 패널을 접기 전까지 기다리는 시간")]
        [SerializeField, Min(0f)] private float completeDelay = 0.4f;
        [SerializeField, Min(0.01f)] private float foldDuration = 0.25f;
        [SerializeField, Min(0.01f)] private float fadeDuration = 0.3f;
        [SerializeField] private Ease closeEase = Ease.InOutSine;
        [SerializeField] private Ease openEase = Ease.InOutSine;

        private readonly List<TutorialObjectiveUI> _objectiveUIs = new();

        private float _expandedWidth;
        private Coroutine _transitionRoutine;

        private void Awake()
        {
            _expandedWidth = guidePanel.rect.width;
        }

        private void OnEnable()
        {
            tutorialManager.OnStepChanged += HandleStepChanged;

            panelGroup.alpha = 0f;
            guidePanel.gameObject.SetActive(false);
            SetPanelWidth(0f);
            HandleStepChanged(tutorialManager.CurrentStep);
        }

        private void OnDisable()
        {
            tutorialManager.OnStepChanged -= HandleStepChanged;

            if (_transitionRoutine != null)
            {
                StopCoroutine(_transitionRoutine);
                _transitionRoutine = null;
            }

            ClearObjectives();
        }

        private void HandleStepChanged(TutorialStep step)
        {
            if (_transitionRoutine != null)
            {
                StopCoroutine(_transitionRoutine);
                _transitionRoutine = null;
            }

            if (step == null && !guidePanel.gameObject.activeSelf) return;

            _transitionRoutine = StartCoroutine(TransitionStep(step));
        }

        private IEnumerator TransitionStep(TutorialStep step)
        {
            bool firstShow = !guidePanel.gameObject.activeSelf;
            if (!firstShow)
            {
                yield return new WaitForSecondsRealtime(completeDelay);

                if (step == null)
                {
                    yield return AnimatePanel(guidePanel.rect.width, 0f, fadeDuration, closeEase);
                    ShowStep(null);
                    _transitionRoutine = null;
                    yield break;
                }

                yield return AnimatePanel(0f, panelGroup.alpha, foldDuration, closeEase);
            }

            ShowStep(step);

            if (step != null)
            {
                SetPanelWidth(0f);
                if (firstShow)
                    yield return AnimatePanel(0f, 1f, fadeDuration, openEase);

                PlaySound(panelOpenSound);
                yield return AnimatePanel(_expandedWidth, 1f, foldDuration, openEase);
            }

            _transitionRoutine = null;
        }

        private IEnumerator AnimatePanel(float targetWidth, float targetAlpha, float duration, Ease ease)
        {
            float startWidth = guidePanel.rect.width;
            float startAlpha = panelGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = EaseUtility.Evaluate(progress, ease);

                SetPanelWidth(Mathf.Max(0f, Mathf.LerpUnclamped(startWidth, targetWidth, eased)));
                panelGroup.alpha = Mathf.Clamp01(Mathf.LerpUnclamped(startAlpha, targetAlpha, eased));
                yield return null;
            }

            SetPanelWidth(targetWidth);
            panelGroup.alpha = targetAlpha;
        }

        private void SetPanelWidth(float width)
        {
            guidePanel.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal, width);
        }

        private void ShowStep(TutorialStep step)
        {
            ClearObjectives();

            guidePanel.gameObject.SetActive(step != null);
            if (step == null) return;

            titleText.text = step.StepData.Title;

            foreach (TutorialObjective objective in step.Objectives)
            {
                if (!objective.ObjectiveData.ShowInUI) continue;

                TutorialObjectiveUI objectiveUI =
                    Instantiate(objectivePrefab, objectiveRoot);

                objectiveUI.Bind(objective);
                objectiveUI.OnCountIncreased += HandleObjectiveCount;
                objectiveUI.OnCompleted += HandleObjectiveCompleted;
                _objectiveUIs.Add(objectiveUI);
            }
        }

        private void ClearObjectives()
        {
            foreach (TutorialObjectiveUI objectiveUI in _objectiveUIs)
            {
                objectiveUI.OnCountIncreased -= HandleObjectiveCount;
                objectiveUI.OnCompleted -= HandleObjectiveCompleted;
                objectiveUI.Unbind();
                objectiveUI.gameObject.SetActive(false);
                Destroy(objectiveUI.gameObject);
            }

            _objectiveUIs.Clear();
        }

        private void HandleObjectiveCount() => PlaySound(objectiveCountSound);
        private void HandleObjectiveCompleted() => PlaySound(objectiveCompleteSound);

        private void PlaySound(SoundClipSO sound)
        {
            if (soundChannel == null || sound == null) return;
            soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(Vector3.zero, sound));
        }
    }
}
