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

        public TutorialStep(TutorialStepDataSO data, TutorialContext context, TutorialStepProgress progress = null)
        {
            StepData = data;
            foreach (TutorialObjectiveEntry entry in data.ObjectiveEntries)
            {
                TutorialObjective objective = entry.Data.CreateRuntime(context);
                TutorialObjectiveProgress saved = data.SaveObjectiveProgress
                    ? progress?.Objectives?.Find(item => item.ObjectiveKey == entry.ProgressKey)
                    : null;
                if (saved != null) objective.RestoreProgress(saved.CurrentCount);
                _objectives.Add(objective);
            }
        }

        public void Begin()
        {
            if (IsRunning) return;
            IsRunning = true;
            _completedCount = 0;

            foreach (TutorialObjective objective in _objectives)
            {
                if (objective.IsCompleted) _completedCount++;
                objective.OnCompleted += HandleObjectiveCompleted;
                objective.OnProgressChanged += HandleProgressChanged;
            }

            if (_completedCount >= _objectives.Count)
            {
                OnCompleted?.Invoke();
                return;
            }

            BeginPendingObjectives();
        }

        private void BeginPendingObjectives()
        {
            foreach (TutorialObjective objective in _objectives)
            {
                if (!IsRunning) break;
                if (objective.IsCompleted) continue;
                objective.Begin();
                if (StepData.StepType == TutorialStepType.Sequential) break;
            }
        }

        public TutorialStepProgress CaptureProgress()
        {
            TutorialStepProgress progress = new()
            {
                StepKey = StepData.ProgressKey,
                Completed = _objectives.TrueForAll(objective => objective.IsCompleted)
            };
            if (!StepData.SaveObjectiveProgress) return progress;

            for (int i = 0; i < _objectives.Count; i++)
            {
                progress.Objectives.Add(new TutorialObjectiveProgress
                {
                    ObjectiveKey = StepData.ObjectiveEntries[i].ProgressKey,
                    CurrentCount = _objectives[i].CurrentCount
                });
            }
            return progress;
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
                BeginPendingObjectives();
        }
    }
}
