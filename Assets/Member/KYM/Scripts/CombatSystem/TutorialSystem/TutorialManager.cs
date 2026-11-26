using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [FormerlySerializedAs("gameplayChannel")]
        [SerializeField] private GameEventChannelSO tutorialChannel;
        [SerializeField] private TutorialStepDataSO[] steps = Array.Empty<TutorialStepDataSO>();

        private int _currentIdx;
        private TutorialStep _currentStep;
        private TutorialContext _context;

        public TutorialStep CurrentStep => _currentStep;
        public event Action<TutorialStep> OnStepChanged;
        public event Action<TutorialStep> OnStepStarted;
        public event Action<TutorialStep> OnStepCompleted;
        public event Action<TutorialStep> OnProgressChanged;
        public UnityEvent OnTutorialCompleted;

        [ContextMenu("튜토리얼 시작")]
        public void BeginTutorial()
        {
            if (_currentStep != null || _currentIdx >= steps.Length || !Application.isPlaying)
                return;

            _context ??= new TutorialContext(player, tutorialChannel);
            BeginCurrentStep();
        }

        private void BeginCurrentStep()
        {
            _currentStep = new TutorialStep(steps[_currentIdx], _context);
            player.PlayerInput.SetInputRestriction(this, _currentStep.StepData.AllowedInputs);
            _currentStep.OnCompleted += HandleStepCompleted;
            _currentStep.OnProgressChanged += HandleProgressChanged;
            TutorialStep step = _currentStep;
            OnStepChanged?.Invoke(_currentStep);
            step.Begin();
            if (_currentStep == step)
                OnStepStarted?.Invoke(step);
        }

        private void HandleStepCompleted()
        {
            TutorialStep completedStep = _currentStep;
            EndCurrentStep();
            OnStepCompleted?.Invoke(completedStep);
            _currentIdx++;

            if (_currentIdx >= steps.Length)
            {
                player.PlayerInput.ClearInputRestriction(this);
                OnStepChanged?.Invoke(null);
                OnTutorialCompleted?.Invoke();
                Debug.Log("튜토리얼 완료");
                return;
            }

            BeginCurrentStep();
        }

        private void HandleProgressChanged()
        {
            OnProgressChanged?.Invoke(_currentStep);
        }

        private void EndCurrentStep()
        {
            TutorialStep step = _currentStep;
            _currentStep = null;
            step.OnCompleted -= HandleStepCompleted;
            step.OnProgressChanged -= HandleProgressChanged;
            step.End();
        }

        private void OnDisable()
        {
            if (_currentStep != null)
            {
                EndCurrentStep();
                OnStepChanged?.Invoke(null);
            }
            if (player != null && player.PlayerInput != null)
                player.PlayerInput.ClearInputRestriction(this);
        }
    }
}
