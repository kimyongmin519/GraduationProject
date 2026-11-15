using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [DefaultExecutionOrder(100)]
    public class TutorialIntroController : AbstractTimelineController
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform playerIntroPoint;
        [SerializeField] private bool startToPlay = false;

        private bool _introActive;
        private bool _playerPlaced;
        private PlayerControlModule _controlModule;
        private Animator _rootAnimator;
        private PlayerRenderer _renderer;
        private PlayerMover _mover;
        private bool _visualWasEnabled;
        private bool _rendererWasEnabled;
        private bool _moverWasEnabled;

        protected override bool OwnsPlayback => _introActive;

        private void OnEnable()
        {
            timeline.OnCompleted += CompleteIntro;
            timeline.OnCancelled += CancelIntro;
            player.OnDeath.AddListener(CancelIntro);
        }

        private void Start()
        {
            if (ShouldSkipPlayback() || player.IsDead || timeline.IsPlaying) return;
            _introActive = true;
            _controlModule = player.GetModule<PlayerControlModule>();
            _controlModule.LockControl();

            player.ChangeState(PlayerState.IDLE, 0f);

            _rootAnimator = player.GetComponent<Animator>();
            _renderer = player.GetModule<PlayerRenderer>();
            _mover = player.GetModule<PlayerMover>();
            _visualWasEnabled = _renderer.Animator.enabled;
            _rendererWasEnabled = _renderer.enabled;
            _moverWasEnabled = _mover.enabled;
            _renderer.enabled = false;
            _mover.enabled = false;
            _renderer.Animator.enabled = false;
            _rootAnimator.enabled = true;

            timeline.Play(introTimeline);
            timeline.Pause();

            if (startToPlay)
                PlayIntro();
        }


        public void PlacePlayerAtIntroPoint()
        {
            if (!_introActive || !timeline.IsPlaying || player.IsDead || _playerPlaced || playerIntroPoint == null)
                return;

            _playerPlaced = true;
            PlayerMover mover = player.GetModule<PlayerMover>();
            mover.Teleport(playerIntroPoint.position, playerIntroPoint.rotation);
        }

        public void PlayIntro()
        {
            if (!_introActive || !timeline.IsPaused) return;
            timeline.Resume();
        }

        private void CompleteIntro()
        {
            if (!_introActive) return;
            _introActive = false;
            MarkPlaybackCompleted();
            CleanUp();
            RequestReturnFade();
            OnTimelineComplete?.Invoke();
        }

        // 사망과 비활성화는 연출만 정리하고 완료 이벤트는 보내지 않는다.
        public void CancelIntro()
        {
            if (!_introActive) return;
            _introActive = false;
            CleanUp();
        }

        private void CleanUp()
        {
            timeline.Cancel();
            _rootAnimator.enabled = false;
            _renderer.Animator.enabled = _visualWasEnabled;
            _renderer.enabled = _rendererWasEnabled;
            _mover.enabled = _moverWasEnabled;
            if (!player.IsDead) player.ChangeState(PlayerState.IDLE, 0.1f);
            _controlModule.UnlockControl();
        }

        private void OnDisable()
        {
            CancelIntro();
            timeline.OnCompleted -= CompleteIntro;
            timeline.OnCancelled -= CancelIntro;
            player.OnDeath.RemoveListener(CancelIntro);
        }
    }
}
