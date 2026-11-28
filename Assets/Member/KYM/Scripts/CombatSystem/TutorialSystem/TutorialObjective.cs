using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public abstract class TutorialObjective
    {
        public TutorialObjectiveDataSO ObjectiveData { get; }

        public int CurrentCount { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsCompleted => CurrentCount >= ObjectiveData.TargetCount;

        public event Action<TutorialObjective> OnProgressChanged;
        public event Action<TutorialObjective> OnCompleted;

        protected TutorialObjective(TutorialObjectiveDataSO data)
        {
            ObjectiveData = data;
        }

        public void Begin()
        {
            if (IsRunning || IsCompleted) return;

            IsRunning = true;
            OnBegin();
        }

        public void End()
        {
            if (!IsRunning) return;

            IsRunning = false;
            OnEnd();
        }

        protected abstract void OnBegin();
        protected abstract void OnEnd();

        protected void AddProgress(int amount = 1)
        {
            if (!IsRunning || IsCompleted) return;

            CurrentCount = Mathf.Clamp(CurrentCount + amount, 0, ObjectiveData.TargetCount);

            OnProgressChanged?.Invoke(this);

            if (IsCompleted)
                OnCompleted?.Invoke(this);
        }

        #region 저장 관련

        public void RestoreProgress(int count) //AddProgress와 다르게 수행했던 기록을 되돌리는 용도로만 쓸거다.
        {
            CurrentCount = Mathf.Clamp(count, 0, ObjectiveData.TargetCount);
        }

        #endregion
    }
}
