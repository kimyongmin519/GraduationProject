using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.FSM;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(BossZone))]
    [DisallowMultipleComponent]
    public class BossIntroController : MonoBehaviour
    {
        [SerializeField] private TimelineManager timeline;
        [SerializeField] private TimelineAsset introTimeline;
        [SerializeField] private BehaviorGraphAgent bossBehavior;

        private BossZone _zone;
        private PlayerController _player;
        private PlayerControlModule _control;
        private bool _completed;

        private void Awake()
        {
            if (timeline == null || introTimeline == null || bossBehavior == null)
            {
                Debug.LogError("보스 인트로의 타임라인과 보스 행동 그래프를 연결해야 합니다.", this);
                enabled = false;
                return;
            }

            _zone = GetComponent<BossZone>();
            bossBehavior.enabled = false;
        }

        private void OnEnable()
        {
            _zone.OnPlayerEnter += HandlePlayerEnter;
            _zone.OnPlayerExit += CancelIntro;
            timeline.OnCompleted += CompleteIntro;
            timeline.OnCancelled += ReleasePlayer;
        }

        private void HandlePlayerEnter(PlayerController player)
        {
            if (!_completed && !_zone.IsCleared && !player.IsDead)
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
            if (_zone == null) return;

            _zone.OnPlayerEnter -= HandlePlayerEnter;
            _zone.OnPlayerExit -= CancelIntro;
            timeline.OnCompleted -= CompleteIntro;
            timeline.OnCancelled -= ReleasePlayer;
            CancelIntro();
        }
    }
}
