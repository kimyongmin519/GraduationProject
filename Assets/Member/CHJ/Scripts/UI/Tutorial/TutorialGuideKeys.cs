using System.Linq;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Tutorial
{
    // 안내판 아래 조각. 지금 단계의 키와 진행 칸을 보여주고, 누르고 있는 키를 금색으로 바꾼다.
    public class TutorialGuideKeys : MonoBehaviour
    {
        private const float Lean = 0.25f; // 안내판의 왼쪽 변이 기운 정도
        private static readonly Color Done = new Color32(240, 194, 92, 255);
        private static readonly Color Left = new Color32(74, 67, 82, 255);

        [SerializeField] private TutorialLessonsSO lessons;
        [SerializeField, Tooltip("접혔다 펴지는 안내판")] private RectTransform guidePanel;
        [SerializeField, Tooltip("가르칠 키가 없는 단계에서 끈다")] private RectTransform body;
        [SerializeField] private TutorialKeyRow keyRow;
        [SerializeField, Tooltip("여러 번 해야 하는 목표의 진행 칸")] private Graphic[] marks;

        [Header("씬에서 연결")]
        [SerializeField] private TutorialManager tutorialManager;

        private TutorialStep _step;
        private TutorialLesson _lesson;
        private TutorialObjective _counted;

        private void LateUpdate()
        {
            // 안내판이 다 접혔을 때 바꿔야, 끝낸 단계의 칸이 채워진 채로 접힌다.
            if (guidePanel.rect.width <= 0f && _step != tutorialManager.CurrentStep) Show(tutorialManager.CurrentStep);
            if (_lesson == null) return;

            // 안내판의 높이가 바뀌어도 왼쪽 변이 한 줄로 이어지게 한다.
            float distance = guidePanel.rect.height / 2f - body.anchoredPosition.y + body.rect.height / 2f;
            body.anchoredPosition = new Vector2(Lean * distance, body.anchoredPosition.y);

            for (int i = 0; i < _lesson.Keys.Length; i++) keyRow.SetPressed(i, _lesson.Keys[i].Input.IsPressed());
            if (_counted == null) return;
            for (int i = 0; i < marks.Length; i++) marks[i].color = i < _counted.CurrentCount ? Done : Left;
        }

        private void OnDisable()
        {
            SetInputs(false);
            _step = null;
            _lesson = null;
        }

        private void Show(TutorialStep step)
        {
            SetInputs(false);
            _step = step;
            _lesson = step != null ? lessons.Find(step.StepData) : null;
            body.gameObject.SetActive(_lesson != null);
            if (_lesson == null) return;

            SetInputs(true);
            keyRow.Show(_lesson);

            _counted = step.Objectives.FirstOrDefault(objective => objective.ObjectiveData.TargetCount > 1);
            int count = _counted?.ObjectiveData.TargetCount ?? 0;
            for (int i = 0; i < marks.Length; i++) marks[i].gameObject.SetActive(i < count);
        }

        private void SetInputs(bool isOn)
        {
            if (_lesson == null) return;
            foreach (TutorialKey key in _lesson.Keys)
            {
                if (isOn) key.Input.Enable();
                else key.Input.Disable();
            }
        }
    }
}
