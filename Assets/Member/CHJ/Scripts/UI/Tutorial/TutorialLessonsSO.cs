using System.Collections.Generic;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Tutorial
{
    [CreateAssetMenu(fileName = "TutorialLessons", menuName = "ChjSO/TutorialLessons")]
    public class TutorialLessonsSO : ScriptableObject
    {
        [SerializeField] private List<TutorialLesson> lessons = new();

        // 가르칠 것이 없는 단계면 null
        public TutorialLesson Find(TutorialStepDataSO step) => lessons.Find(lesson => lesson.Step == step);
    }
}
