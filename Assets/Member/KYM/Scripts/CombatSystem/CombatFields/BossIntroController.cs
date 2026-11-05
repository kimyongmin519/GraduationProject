using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Player.FSM;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [DisallowMultipleComponent]
    public class BossIntroController : AbstractTimelineController
    {
        [SerializeField] private BossZone bossZone;
        [SerializeField] private Transform playerIntroPoint;
        [SerializeField] private BehaviorGraphAgent bossBehavior;

        private PlayerController _player;
        private PlayerControlModule _control;
        private bool _completed;
        private bool _playerPlaced;
        private PlayerRenderer _playerRenderer;
        private PlayerMover _playerMover;
        private Animator _visualAnimator;
        private bool _rendererWasEnabled;
        private bool _moverWasEnabled;
        private bool _animatorWasEnabled;
        private NavAgentRenderer _bossRenderer;
        private bool _bossRendererWasEnabled;
        private bool _bossAnimatorWasEnabled;
        private Animator _playerRootAnimator;
        private Animator _bossRootAnimator;
        private RigBuilder _bossRootRig;
        private RigBuilder _bossVisualRig;
        private bool _bossVisualRigWasEnabled;

        public event System.Action OnIntroCompleted;

        protected override bool OwnsPlayback => _control != null;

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

        protected override void Update()
        {
            base.Update();

            if (_player == null || _player.IsDead || _control != null
                || !timeline.isActiveAndEnabled || timeline.IsPlaying) return;

            PlayerControlModule control = _player.GetModule<PlayerControlModule>();
            if (control.IsLocked) return;

            _control = control;
            _player.OnDeath.AddListener(CancelIntro);
            _control.LockControl();
            _player.ChangeState(PlayerState.IDLE, 0f);
            PausePlayerAnimation();
            PauseBossAnimation();
            _playerRootAnimator = _player.GetComponent<Animator>();
            _bossRootAnimator = bossBehavior.GetComponent<Animator>();
            _playerRootAnimator.enabled = true;
            _bossRootAnimator.enabled = true;
            _bossRootRig = _bossRootAnimator.GetComponent<RigBuilder>();
            if (_bossRootRig != null) _bossRootRig.enabled = true;
            _playerPlaced = false;
            timeline.Play(introTimeline);
        }

        public void PlacePlayerAtIntroPoint()
        {
            if (_control == null || !timeline.IsPlaying || _player.IsDead || _playerPlaced || playerIntroPoint == null)
                return;

            _playerPlaced = true;
            PlayerMover mover = _player.GetModule<PlayerMover>();
            mover.Teleport(playerIntroPoint.position, playerIntroPoint.rotation);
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
            if (ownsTimeline) timeline.Cancel();
            ReleasePlayer();
        }

        private void PausePlayerAnimation()
        {
            _playerRenderer = _player.GetModule<PlayerRenderer>();
            _playerMover = _player.GetModule<PlayerMover>();
            _visualAnimator = _playerRenderer.Animator;
            _rendererWasEnabled = _playerRenderer.enabled;
            _moverWasEnabled = _playerMover.enabled;
            _animatorWasEnabled = _visualAnimator.enabled;
            _playerRenderer.enabled = false;
            _playerMover.enabled = false;
            // 루트 Animator가 Timeline을 재생하는 동안 자식 Animator의 본 제어를 멈춘다.
            if (_visualAnimator.gameObject != _player.gameObject)
                _visualAnimator.enabled = false;
        }

        private void RestorePlayerAnimation()
        {
            if (_playerRenderer == null) return;
            _visualAnimator.enabled = _animatorWasEnabled;
            _playerRenderer.enabled = _rendererWasEnabled;
            _playerMover.enabled = _moverWasEnabled;
            if (!_player.IsDead) _player.ChangeState(PlayerState.IDLE, 0f);
            _playerRenderer = null;
            _playerMover = null;
            _visualAnimator = null;
        }

        private void PauseBossAnimation()
        {
            _bossRenderer = bossBehavior.GetComponent<AbstractEnemy>().GetModule<NavAgentRenderer>();
            _bossRendererWasEnabled = _bossRenderer.enabled;
            _bossAnimatorWasEnabled = _bossRenderer.Animator.enabled;
            _bossVisualRig = _bossRenderer.GetComponent<RigBuilder>();
            if (_bossVisualRig != null)
            {
                _bossVisualRigWasEnabled = _bossVisualRig.enabled;
                _bossVisualRig.enabled = false;
            }
            _bossRenderer.enabled = false;
            _bossRenderer.Animator.enabled = false;
        }

        private void RestoreBossAnimation()
        {
            if (_bossRenderer == null) return;
            _bossRenderer.Animator.enabled = _bossAnimatorWasEnabled;
            if (_bossVisualRig != null) _bossVisualRig.enabled = _bossVisualRigWasEnabled;
            _bossRenderer.enabled = _bossRendererWasEnabled;
            _bossRenderer = null;
        }

        private void ReleasePlayer()
        {
            if (_control != null)
            {
                if (_player != null) _player.OnDeath.RemoveListener(CancelIntro);
                _playerRootAnimator.enabled = false;
                if (_bossRootRig != null) _bossRootRig.enabled = false;
                _bossRootAnimator.enabled = false;
                RestorePlayerAnimation();
                RestoreBossAnimation();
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
