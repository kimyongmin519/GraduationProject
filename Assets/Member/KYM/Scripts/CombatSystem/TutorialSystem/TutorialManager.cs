using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private GameEventChannelSO gameplayChannel;
        [SerializeField] private TutorialStepDataSO[] steps = Array.Empty<TutorialStepDataSO>();

        private int _currentIdx;
        private TutorialStep _currentStep;
        private TutorialContext _context;

        public TutorialStep CurrentStep => _currentStep;
        public event Action<TutorialStep> OnStepChanged;
        public event Action<TutorialStep> OnProgressChanged;
        public UnityEvent OnTutorialCompleted;

        [ContextMenu("튜토리얼 시작")]
        public void BeginTutorial()
        {
            if (_currentStep != null || _currentIdx >= steps.Length
                || !Application.isPlaying || !isActiveAndEnabled)
                return;

            _context ??= new TutorialContext(player, gameplayChannel);
            BeginCurrentStep();
        }

        private void BeginCurrentStep()
        {
            _currentStep = new TutorialStep(steps[_currentIdx], _context);
            _currentStep.OnCompleted += HandleStepCompleted;
            _currentStep.OnProgressChanged += HandleProgressChanged;
            OnStepChanged?.Invoke(_currentStep);
            _currentStep.Begin();
        }

        private void HandleStepCompleted()
        {
            EndCurrentStep();
            _currentIdx++;

            if (_currentIdx >= steps.Length)
            {
                OnStepChanged?.Invoke(null);
                OnTutorialCompleted?.Invoke();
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
            if (_currentStep == null) return;
            EndCurrentStep();
            OnStepChanged?.Invoke(null);
        }
    }
}
