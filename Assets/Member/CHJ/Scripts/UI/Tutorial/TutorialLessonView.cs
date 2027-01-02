using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Member.CHJ.Scripts.UI.Tutorial
{
    // 영상과 키, 설명을 보여준다. 키는 영상에 맞춰 눌린다.
    public class TutorialLessonView : UIView
    {
        [field: SerializeField] public Button CloseButton { get; private set; }

        [Header("영상")]
        [SerializeField, Tooltip("미리 불러올 수 있게 꺼지지 않는 곳에 둔다")] private VideoPlayer player;
        [SerializeField] private RawImage screen;

        [Header("글자")]
        [SerializeField] private TMP_Text title;
        [SerializeField, Tooltip("몇 번째 단계인지")] private TMP_Text number;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text tip;
        [SerializeField] private TutorialKeyRow keyRow;

        private TutorialLesson _lesson;

        private void Update()
        {
            if (!IsVisible || _lesson == null) return;
            bool isReady = player.isPrepared && player.frame >= 0;
            screen.enabled = isReady;
            if (!isReady) return;

            screen.texture = player.texture;
            for (int i = 0; i < _lesson.Keys.Length; i++) keyRow.SetPressed(i, _lesson.Keys[i].IsPressedAt(player.time));
        }

        public void Prepare(TutorialLesson lesson)
        {
            player.clip = lesson.Clip;
            player.Prepare();
        }

        public void Play(TutorialLesson lesson, int step, int stepCount)
        {
            _lesson = lesson;
            title.text = lesson.Title;
            number.text = $"{step} / {stepCount}";
            description.text = lesson.Description;
            tip.text = lesson.Tip;
            keyRow.Show(lesson);

            screen.enabled = false;
            player.Play();
        }

        public void Pause() => player.Pause();
    }
}
