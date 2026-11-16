using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.SaveObjs;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    public class BossDefeatTimelineController : AbstractTimelineController
    {
        [SerializeField] private BossZone bossZone;
        [SerializeField] private SaveAnimateObj doorToOpenOnRestore;

        private void Start()
        {
            if (bossZone != null && bossZone.IsCleared && doorToOpenOnRestore != null)
                doorToOpenOnRestore.SetIsOn(true);
        }

        private PlayerController _player;
        private PlayerControlModule _control;
        private bool _pending;
        private bool _ownsPlayback;

        protected override bool OwnsPlayback => _ownsPlayback;

        private void OnEnable()
        {
            if (bossZone == null || timeline == null) return;

            bossZone.OnPlayerEnter += TrackPlayer;
            bossZone.OnPlayerExit += HandlePlayerExit;
            bossZone.OnCombatCleared += RequestPlayback;
            timeline.OnCompleted += HandleCompleted;
            timeline.OnCancelled += HandleCancelled;
        }

        private void OnDisable()
        {
            if (bossZone == null || timeline == null) return;

            bossZone.OnPlayerEnter -= TrackPlayer;
            bossZone.OnPlayerExit -= HandlePlayerExit;
            bossZone.OnCombatCleared -= RequestPlayback;
            CancelPlayback();
            timeline.OnCompleted -= HandleCompleted;
            timeline.OnCancelled -= HandleCancelled;
            _player = null;
        }

        private void TrackPlayer(PlayerController player) => _player = player;

        private void HandlePlayerExit()
        {
            if (_control != null) return;

            _pending = false;
            _player = null;
        }

        private void RequestPlayback()
        {
            _pending = _player != null && introTimeline != null && !ShouldSkipPlayback();
        }

        protected override void Update()
        {
            base.Update();
            if (!_pending || timeline.IsPlaying) return;

            if (_player == null || _player.IsDead)
            {
                _pending = false;
                return;
            }

            PlayerControlModule control = _player.GetModule<PlayerControlModule>();
            if (control.IsLocked) return;

            _pending = false;
            _control = control;
            _player.OnDeath.AddListener(CancelPlayback);
            _control.LockControl();
            PlayAfterFade(BeginPlayback);
        }

        private void BeginPlayback()
        {
            if (timeline.IsPlaying)
            {
                RecoverAfterCancellation();
                return;
            }

            _player.ChangeState(PlayerState.IDLE, 0f);
            _ownsPlayback = true;
            timeline.Play(introTimeline);
        }

        private void HandleCompleted()
        {
            if (!OwnsPlayback) return;

            MarkPlaybackCompleted();
            ReleaseControl();
            RequestReturnFade();
            OnTimelineComplete?.Invoke();
        }

        private void HandleCancelled()
        {
            if (!OwnsPlayback) return;

            RecoverAfterCancellation();
        }

        private void CancelPlayback()
        {
            _pending = false;
            if (OwnsPlayback)
                timeline.Cancel();
            else if (CancelPendingFade())
                ReleaseControl();
        }

        private void RecoverAfterCancellation()
        {
            RevealScreen();
            ReleaseControl();
        }

        private void ReleaseControl()
        {
            _ownsPlayback = false;
            if (_player != null)
                _player.OnDeath.RemoveListener(CancelPlayback);
            _control.UnlockControl();
            _control = null;
        }
    }
}
