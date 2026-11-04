using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.FSM;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [DisallowMultipleComponent]
    public class BossIntroController : MonoBehaviour
    {
        [SerializeField] private BossZone bossZone;
        [SerializeField] private TimelineManager timeline;
        [SerializeField] private TimelineAsset introTimeline;
        [SerializeField] private BehaviorGraphAgent bossBehavior;

        private PlayerController _player;
        private PlayerControlModule _control;
        private bool _completed;

        public event System.Action OnIntroCompleted;

        private void Awake()
        {
            if (bossZone == null || timeline == null || introTimeline == null || bossBehavior == null)
            {
                Debug.LogError("보스존, 인트로 타임라인과 보스 행동 그래프를 연결해야 합니다.", this);
                enabled = false;
                return;
            }

            bossBehavior.enabled = false;
        }

        private void OnEnable()
        {
            bossZone.OnPlayerEnter += HandlePlayerEnter;
            bossZone.OnPlayerExit += CancelIntro;
            timeline.OnCompleted += CompleteIntro;
            timeline.OnCancelled += ReleasePlayer;
        }

        private void HandlePlayerEnter(PlayerController player)
        {
            if (!_completed && !bossZone.IsCleared && !player.IsDead)
                _player = player;
        }

        private void Update()
        {
            if (_player == null || _player.IsDead || _control != null
                || !timeline.isActiveAndEnabled || timeline.IsPlaying) return;

            PlayerControlModule control = _player.GetModule<PlayerControlModule>();
            if (control.IsLocked) return;

            _control = control;
            _player.OnDeath.AddListener(CancelIntro);
            _control.LockControl();
            _player.ChangeState(PlayerState.IDLE, 0f);
            timeline.Play(introTimeline);
        }

        private void CompleteIntro()
        {
            if (_control == null) return;

            _completed = true;
            ReleasePlayer();
            bossBehavior.enabled = true;
            OnIntroCompleted?.Invoke();
        }

        private void CancelIntro()
        {
            bool ownsTimeline = _control != null;
            ReleasePlayer();
            if (ownsTimeline) timeline.Cancel();
        }

        private void ReleasePlayer()
        {
            if (_control != null)
            {
                if (_player != null) _player.OnDeath.RemoveListener(CancelIntro);
                _control.UnlockControl();
            }
            _control = null;
            _player = null;
        }

        private void OnDisable()
        {
            if (bossZone == null || timeline == null) return;

            bossZone.OnPlayerEnter -= HandlePlayerEnter;
            bossZone.OnPlayerExit -= CancelIntro;
            timeline.OnCompleted -= CompleteIntro;
            timeline.OnCancelled -= ReleasePlayer;
            CancelIntro();
        }
    }
}
