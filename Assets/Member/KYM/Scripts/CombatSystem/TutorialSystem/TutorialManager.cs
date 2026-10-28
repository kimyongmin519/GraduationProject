using System;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private TutorialStep[] steps;
        
        private int _currentIdx = 0;
        private TutorialStep _currentStep;

        public UnityEvent OnTutorialCompleted;

        public void BeginTutorial()
        {
            if (_currentStep != null || _currentIdx >= steps.Length)
                return;
            
            BeginCurrentStep();
        }
        
        private void BeginCurrentStep()
        {
            _currentStep = steps[_currentIdx];
            _currentStep.OnCompleted += HandleStepCompleted;
            _currentStep.Begin();
        }

        private void HandleStepCompleted()
        {
            _currentStep.OnCompleted -= HandleStepCompleted;
            _currentStep.End();
            _currentStep = null;

            _currentIdx++;

            if (_currentIdx >= steps.Length)
            {
                OnTutorialCompleted?.Invoke();
                return;
            }

            BeginCurrentStep();
        }

        private void OnDestroy()
        {
            if (_currentStep == null) return;
            
            _currentStep.OnCompleted -= HandleStepCompleted;
            _currentStep.End();
        }
    }
}