using System;
using System.Collections.Generic;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class TutorialStep
    {
        private readonly List<TutorialObjective> _objectives = new();
        private int _completedCount;

        public TutorialStepDataSO StepData { get; }
        public IReadOnlyList<TutorialObjective> Objectives => _objectives;
        public bool IsRunning { get; private set; }

        public event Action OnCompleted;
        public event Action OnProgressChanged;

        public TutorialStep(TutorialStepDataSO data, TutorialContext context)
        {
            StepData = data;
            foreach (TutorialObjectiveDataSO objectiveData in data.Objectives)
                _objectives.Add(objectiveData.CreateRuntime(context));
        }

        public void Begin()
        {
            if (IsRunning || (_objectives.Count > 0 && _completedCount >= _objectives.Count)) return;
            IsRunning = true;

            foreach (TutorialObjective objective in _objectives)
            {
                objective.OnCompleted += HandleObjectiveCompleted;
                objective.OnProgressChanged += HandleProgressChanged;
            }

            if (_objectives.Count == 0)
            {
                OnCompleted?.Invoke();
                return;
            }

            if (StepData.StepType == TutorialStepType.Sequential)
            {
                _objectives[_completedCount].Begin();
            }
            else
            {
                foreach (TutorialObjective objective in _objectives)
                {
                    if (!IsRunning) break;
                    objective.Begin();
                }
            }
        }

        public void End()
        {
            if (!IsRunning) return;
            IsRunning = false;

            foreach (TutorialObjective objective in _objectives)
            {
                objective.OnCompleted -= HandleObjectiveCompleted;
                objective.OnProgressChanged -= HandleProgressChanged;
                objective.End();
            }
        }

        private void HandleProgressChanged(TutorialObjective objective)
        {
            OnProgressChanged?.Invoke();
        }

        private void HandleObjectiveCompleted(TutorialObjective objective)
        {
            objective.End();
            _completedCount++;

            if (_completedCount >= _objectives.Count)
            {
                OnCompleted?.Invoke();
                return;
            }

            if (StepData.StepType == TutorialStepType.Sequential)
                _objectives[_completedCount].Begin();
        }
    }
}
