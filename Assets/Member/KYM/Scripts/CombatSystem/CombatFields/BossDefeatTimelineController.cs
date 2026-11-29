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

        private PlayerController _player;
        private PlayerControlModule _control;
        private bool _pending;
        private bool _ownsPlayback;

        protected override bool OwnsPlayback => _ownsPlayback;
        protected override PlayerController ControlPlayer => _player;

        private void OnEnable()
        {
            if (bossZone == null || timeline == null) return;

            bossZone.OnPlayerEnter += TrackPlayer;
            bossZone.OnPlayerExit += HandlePlayerExit;
            bossZone.OnCombatCleared += HandleCombatCleared;
            timeline.OnCompleted += HandleCompleted;
            timeline.OnCancelled += HandleCancelled;
        }

        protected override void OnDisable()
        {
            if (bossZone == null || timeline == null) return;

            bossZone.OnPlayerEnter -= TrackPlayer;
            bossZone.OnPlayerExit -= HandlePlayerExit;
            bossZone.OnCombatCleared -= HandleCombatCleared;
            CancelPlayback();
            timeline.OnCompleted -= HandleCompleted;
            timeline.OnCancelled -= HandleCancelled;
            _player = null;
            base.OnDisable();
        }

        private void TrackPlayer(PlayerController player) => _player = player;

        private void HandlePlayerExit()
        {
            if (_control != null) return;

            _pending = false;
            _player = null;
        }

        private void HandleCombatCleared()
        {
            _pending = _player != null && introTimeline != null && !ShouldSkipPlayback();
            MarkPlaybackCompleted();
        }

        private void Update()
        {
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
            PlayTimeline();
        }

        private void HandleCompleted()
        {
            if (!OwnsPlayback) return;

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
            ReleasePlayerControl();
            _control = null;
        }
    }
}
