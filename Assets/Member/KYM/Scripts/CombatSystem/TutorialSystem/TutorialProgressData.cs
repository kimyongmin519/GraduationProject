using System;
using System.Collections.Generic;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [Serializable]
    public class TutorialProgressData
    {
        public bool HasStarted;
        public List<TutorialStepProgress> Steps = new();
    }

    [Serializable]
    public class TutorialStepProgress
    {
        public string StepKey;
        public bool Completed;
        public List<TutorialObjectiveProgress> Objectives = new();
    }

    [Serializable]
    public class TutorialObjectiveProgress
    {
        public string ObjectiveKey;
        public int CurrentCount;
    }
}
