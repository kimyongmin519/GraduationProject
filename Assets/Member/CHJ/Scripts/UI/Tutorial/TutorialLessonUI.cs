using System.Collections.Generic;
using System.Linq;
using Member.CHJ.Scripts.UI.Alert;
using Member.KDH._03.Scripts.NpcTalk;
using Member.KDH._03.Scripts.Shop;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Tutorial
{
    // 처음 하는 행동이 나오면 게임을 멈추고 영상으로 보여준다.
    public class TutorialLessonUI : AbstractUI<TutorialLessonView>, IConfirmWindow
    {
        [SerializeField] private TutorialLessonsSO lessons;
        [SerializeField] private PlayerInputSO playerInput;
        [SerializeField, Min(0f), Tooltip("단계가 시작되고 창이 열릴 때까지의 시간")] private float openDelay = 0.65f;
        [SerializeField, Min(0f), Tooltip("연타하던 F에 바로 닫히지 않게 막는 시간")] private float confirmDelay = 0.5f;

        [Header("씬에서 연결")]
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private TimeScaleController timeScale;

        private readonly HashSet<TutorialLesson> _shown = new();
        private TutorialLesson _next;
        private bool _hasStep;
        private float _openTime;
        private bool _isConfirmed;

        // 인벤토리, 대화, 알림이 끝나고, 타격 연출로 느려진 시간도 돌아온 뒤에 연다.
        private bool CanOpen => Time.unscaledTime >= _openTime && Time.timeScale >= 1f
            && playerInput.IsInputAllowed(PlayerInputMask.Move) && !TalkManager.IsTalking && !ShopUI.IsOpen && !AlertEvents.IsPlaying;

        protected override void Awake()
        {
            base.Awake();
            tutorialManager.OnStepChanged += HandleStepChanged;
        }

        protected override void OnDestroy()
        {
            tutorialManager.OnStepChanged -= HandleStepChanged;
            base.OnDestroy();
        }

        protected override void OnInitialize() => View.CloseButton.onClick.AddListener(Confirm);

        // 누른 F가 상호작용으로 이어지지 않게, 키를 다 읽은 뒤에 닫는다.
        private void LateUpdate()
        {
            if (_isConfirmed) RequestClose();
            else if (!IsOpen && _next != null && CanOpen) RequestOpen(Type);
        }

        public void Confirm()
        {
            if (IsOpen && Time.unscaledTime >= _openTime + confirmDelay) _isConfirmed = true;
        }

        protected override void OnOpen()
        {
            _openTime = Time.unscaledTime;
            _shown.Add(_next);
            timeScale.SetBaseTimeScale(0f);
            RequestClose(UIType.Guide);

            int done = tutorialManager.Steps.TakeWhile(step => step != _next.Step).Count();
            View.Play(_next, done + 1, tutorialManager.Steps.Count);
            _next = null;
        }

        protected override void OnClose()
        {
            _isConfirmed = false;
            View.Pause();
            if (timeScale != null) timeScale.SetBaseTimeScale(1f);
            else Time.timeScale = 1f;
            if (gameObject.scene.isLoaded) RequestOpen(UIType.Guide); // 씬이 사라지는 중에는 열지 않는다
        }

        private void HandleStepChanged(TutorialStep step)
        {
            bool isResuming = !_hasStep;
            _hasStep = step != null;
            TutorialLesson lesson = step != null ? lessons.Find(step.StepData) : null;
            _next = lesson == null || lesson.Clip == null || _shown.Contains(lesson) ? null : lesson;
            if (_next == null) return;

            if (isResuming) RequestClose(UIType.Guide); // 끝낸 단계를 보여줄 것이 없으면 바로 숨긴다
            _openTime = Time.unscaledTime + openDelay;
            View.Prepare(_next);
        }
    }
}
