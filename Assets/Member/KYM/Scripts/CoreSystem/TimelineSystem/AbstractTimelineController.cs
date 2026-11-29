using System;
using UnityEngine;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Player;
using UnityEngine.Events;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    public abstract class AbstractTimelineController : MonoBehaviour, ISaveable
    {
        private bool _playbackCompleted;
        public bool PlaybackCompleted => _playbackCompleted;

        [SerializeField] protected TimelineManager timeline;
        [SerializeField] protected TimelineAsset introTimeline;
        [SerializeField] private bool playOnce;
        [Tooltip("체크하면 재생 중 기존 BGM을 정지하고, 종료 후 처음부터 다시 재생합니다.")]
        [SerializeField] private bool stopBgmDuringTimeline = true;
        [SerializeField, Min(1)] private int skipFramesBeforeEnd = 10;

        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] protected GameEventChannelSO playerChannel;
        [SerializeField, Min(0f)] private float fadeBeforePlayDuration = 0.5f;
        
        [field:Header("세이브 관련")]
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        private bool _isFadePending;
        private int _fadeRequestVersion;
        private PlayerController _lockedPlayer;


        public UnityEvent OnTimelineComplete;

        protected abstract bool OwnsPlayback { get; }
        protected virtual PlayerController ControlPlayer => FindAnyObjectByType<PlayerController>();

        public string GetSaveData() => ShouldSkipPlayback().ToString();

        public void RestoreData(string data)
        {
            _playbackCompleted = bool.TryParse(data, out bool completed) && completed;
        }

        protected bool ShouldSkipPlayback() => playOnce && _playbackCompleted;

        protected void MarkPlaybackCompleted()
        {
            if (playOnce)
                _playbackCompleted = true;
        }

        protected void PlayAfterFade(Action onScreenCovered)
        {
            LockPlayerControl();
            int version = ++_fadeRequestVersion;
            _isFadePending = true;
            uiChannel.RaiseEvent(SceneLoadEvents.FadeIn.InitData(fadeBeforePlayDuration, () =>
            {
                if (!_isFadePending || _fadeRequestVersion != version) return;

                _isFadePending = false;
                onScreenCovered();
            }));
        }

        /// <summary>
        /// 페이드 취소후 화면 복원을 말함
        /// </summary>
        protected bool CancelPendingFade()
        {
            if (!_isFadePending) return false;

            _isFadePending = false;
            _fadeRequestVersion++;
            ReleasePlayerControl();
            RevealScreen();
            return true;
        }

        protected void RevealScreen() => uiChannel.RaiseEvent(SceneLoadEvents.FadeOut.InitData(fadeBeforePlayDuration));

        protected void RequestReturnFade() => uiChannel.RaiseEvent(SceneLoadEvents.TimelineReturnFade);

        protected void PlayTimeline()
        {
            if (timeline.IsPlaying) return;
            if (introTimeline == null)
            {
                ReleasePlayerControl();
                return;
            }

            LockPlayerControl();
            timeline.OnEnded += ReleasePlayerControl;
            timeline.Play(introTimeline, skipFramesBeforeEnd, stopBgmDuringTimeline);
        }

        private void LockPlayerControl()
        {
            if (_lockedPlayer != null) return;

            _lockedPlayer = ControlPlayer;
            if (_lockedPlayer != null)
                playerChannel.RaiseEvent(PlayerEvents.SetControlLock.InitData(_lockedPlayer, true));
        }

        protected void ReleasePlayerControl()
        {
            if (timeline != null) timeline.OnEnded -= ReleasePlayerControl;
            if (_lockedPlayer == null) return;

            PlayerController player = _lockedPlayer;
            _lockedPlayer = null;
            playerChannel.RaiseEvent(PlayerEvents.SetControlLock.InitData(player, false));
        }

        protected virtual void OnDisable()
        {
            CancelPendingFade();
            ReleasePlayerControl();
        }

        public void SkipIntro()
        {
            if (!OwnsPlayback || !timeline.IsPlaying) return;
            timeline.SkipToEnding(skipFramesBeforeEnd);
        }
    }
}
