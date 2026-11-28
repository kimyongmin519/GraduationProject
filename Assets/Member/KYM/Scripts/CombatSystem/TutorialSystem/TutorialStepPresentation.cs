using System;
using System.Collections.Generic;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialStepPresentation : MonoBehaviour
    {
        [Serializable]
        private class StepPresentation
        {
            [SerializeField] private TutorialStepDataSO stepData;
            [Header("시작 시 활성화할 오브젝트")]
            [SerializeField] private GameObject[] activateOnStart = Array.Empty<GameObject>();
            [Header("완료 시 비활성화할 오브젝트")]
            [SerializeField] private GameObject[] deactivateOnComplete = Array.Empty<GameObject>();
            [SerializeField, Min(0f)] private float fadeDuration = 0.3f;
            [SerializeField] private UnityEvent onStarted;
            [SerializeField] private UnityEvent onCompleted;

            public TutorialStepDataSO StepData => stepData;
            private readonly Dictionary<GameObject, ITransparencyFade> _fades = new();
            private readonly Dictionary<GameObject, (bool Active, float Opacity)> _initialStates = new();

            public void Initialize()
            {
                CacheFades(activateOnStart);
                CacheFades(deactivateOnComplete);
            }

            private void CacheFades(GameObject[] targets)
            {
                foreach (GameObject target in targets)
                {
                    if (target != null && !_fades.ContainsKey(target))
                        _fades.Add(target, target.GetComponent<ITransparencyFade>());
                }
            }

            public void Begin()
            {
                SetVisible(activateOnStart, true);
                onStarted?.Invoke();
            }

            public void CaptureInitialState()
            {
                foreach (var pair in _fades)
                    _initialStates[pair.Key] = (pair.Key.activeSelf, pair.Value?.Opacity ?? 1f);
            }

            public void RestoreInitialState()
            {
                foreach (var pair in _initialStates)
                {
                    GameObject target = pair.Key;
                    if (pair.Value.Active) target.SetActive(true);
                    _fades[target]?.SetOpacityImmediate(pair.Value.Opacity);
                    if (!pair.Value.Active) target.SetActive(false);
                }
            }

            public void ApplyCompletedState()
            {
                SetVisibleImmediate(activateOnStart, true);
                SetVisibleImmediate(deactivateOnComplete, false);
            }

            public void RestoreRunningState() => SetVisibleImmediate(activateOnStart, true);

            private void SetVisibleImmediate(GameObject[] targets, bool visible)
            {
                foreach (GameObject target in targets)
                {
                    if (target == null) continue;
                    if (visible) target.SetActive(true);
                    _fades[target]?.SetOpacityImmediate(visible ? 1f : 0f);
                    if (!visible) target.SetActive(false);
                }
            }

            public void Complete()
            {
                SetVisible(deactivateOnComplete, false);
                onCompleted?.Invoke();
            }

            private void SetVisible(GameObject[] targets, bool visible)
            {
                foreach (GameObject target in targets)
                {
                    if (target == null) continue;
                    ITransparencyFade fade = _fades[target];
                    if (fade == null)
                    {
                        target.SetActive(visible);
                        continue;
                    }

                    if (!target.activeSelf) fade.SetOpacityImmediate(0f);
                    if (visible) target.SetActive(true);
                    fade.FadeTo(visible ? 1f : 0f, fadeDuration, () =>
                    {
                        if (!visible) target.SetActive(false);
                    });
                }
            }
        }

        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private StepPresentation[] presentations = Array.Empty<StepPresentation>();

        private void Awake()
        {
            foreach (StepPresentation presentation in presentations)
                presentation.Initialize();
        }

        private void OnEnable()
        {
            tutorialManager.OnStepStarted += HandleStepStarted;
            tutorialManager.OnStepCompleted += HandleStepCompleted;
            tutorialManager.OnProgressRestored += HandleProgressRestored;
            if (_initialized && tutorialManager.IsProgressReady) HandleProgressRestored();
        }

        private bool _initialized;

        private void Start()
        {
            foreach (StepPresentation presentation in presentations)
                presentation.CaptureInitialState();
            _initialized = true;
        }

        private void OnDisable()
        {
            tutorialManager.OnStepStarted -= HandleStepStarted;
            tutorialManager.OnStepCompleted -= HandleStepCompleted;
            tutorialManager.OnProgressRestored -= HandleProgressRestored;
        }

        private void HandleProgressRestored()
        {
            foreach (StepPresentation presentation in presentations)
                presentation.RestoreInitialState();

            foreach (TutorialStepDataSO step in tutorialManager.Steps)
            {
                if (!tutorialManager.IsStepCompleted(step)) continue;
                foreach (StepPresentation presentation in presentations)
                {
                    if (presentation.StepData == step) presentation.ApplyCompletedState();
                }
            }

            TutorialStep current = tutorialManager.CurrentStep;
            if (current == null) return;
            foreach (StepPresentation presentation in presentations)
            {
                if (presentation.StepData == current.StepData) presentation.RestoreRunningState();
            }
        }

        private void HandleStepStarted(TutorialStep step)
        {
            foreach (StepPresentation presentation in presentations)
            {
                if (presentation.StepData == step.StepData)
                    presentation.Begin();
            }
        }

        private void HandleStepCompleted(TutorialStep step)
        {
            foreach (StepPresentation presentation in presentations)
            {
                if (presentation.StepData == step.StepData)
                    presentation.Complete();
            }
        }
    }
}
