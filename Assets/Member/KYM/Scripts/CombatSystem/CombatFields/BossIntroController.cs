using System;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [DisallowMultipleComponent]
    public class BossIntroController : AbstractTimelineController
    {
        [SerializeField] private BossZone bossZone;
        [SerializeField] private Transform playerIntroPoint;
        [SerializeField] private GameObject bossActor;
        [SerializeField] private AbstractEnemy bossPrefab;
        [SerializeField] private Transform bossSpawnPoint;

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
        private Animator _playerRootAnimator;

        public AbstractEnemy SpawnedBoss { get; private set; }
        public event Action<AbstractEnemy> OnBossIntroCompleted;

        protected override bool OwnsPlayback => _control != null;
        protected override PlayerController ControlPlayer => _player;

        private void Awake()
        {
            if (bossZone == null || timeline == null || introTimeline == null || bossActor == null
                || bossPrefab == null || bossSpawnPoint == null)
            {
                Debug.LogError("보스존, 인트로 타임라인, 연출 모델, 보스 프리팹과 소환 지점을 연결해야 합니다.", this);
                enabled = false;
                return;
            }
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

        private void Start()
        {
            if (bossZone.IsCleared)
                bossActor.SetActive(false);
        }

        private void Update()
        {
            if (_player == null || _player.IsDead || _control != null
                || !timeline.isActiveAndEnabled || timeline.IsPlaying) return;

            PlayerControlModule control = _player.GetModule<PlayerControlModule>();
            if (control.IsLocked) return;

            if (ShouldSkipPlayback())
            {
                bossActor.SetActive(false);
                SpawnBossAndComplete();
                return;
            }

            _control = control;
            _player.OnDeath.AddListener(CancelIntro);
            PlayAfterFade(BeginPlayback);
        }

        private void BeginPlayback()
        {
            _player.ChangeState(PlayerState.IDLE, 0f);
            PausePlayerAnimation();

            _playerRootAnimator = _player.GetComponent<Animator>();
            _playerRootAnimator.enabled = true;
            _playerPlaced = false;

            PlayTimeline();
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

            MarkPlaybackCompleted();
            SpawnBossAndComplete();
            RequestReturnFade();
            OnTimelineComplete?.Invoke();
        }

        private void SpawnBossAndComplete()
        {
            _completed = true;
            int count = Mathf.Max(1, bossZone.BossSpawnCount);
            int columns = Mathf.CeilToInt(Mathf.Sqrt(count));
            int rows = Mathf.CeilToInt((float)count / columns);
            float spacing = bossZone.BossSpawnSpacing;

            for (int i = 0; i < count; i++)
            {
                Vector3 offset = new(
                    (i % columns - (columns - 1) * 0.5f) * spacing,
                    0f,
                    (i / columns - (rows - 1) * 0.5f) * spacing);
                Vector3 position = bossSpawnPoint.position + bossSpawnPoint.rotation * offset;
                if (count > 1)
                {
                    if (NavMesh.SamplePosition(position, out NavMeshHit hit, spacing * 0.5f, NavMesh.AllAreas))
                        position = hit.position;
                    else
                        position = bossSpawnPoint.position;
                }

                AbstractEnemy boss = Instantiate(bossPrefab, position, bossSpawnPoint.rotation, bossSpawnPoint.parent);
                bossZone.RegisterEnemy(boss);
                if (i == 0) SpawnedBoss = boss;
            }
            bossZone.PlayBattleMusic(SpawnedBoss);
            ReleasePlayer();
            OnBossIntroCompleted?.Invoke(SpawnedBoss);
        }

        private void CancelIntro()
        {
            if (!CancelPendingFade() && _control != null)
                timeline.Cancel();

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

        private void ReleasePlayer()
        {
            if (_control != null)
            {
                if (_player != null) _player.OnDeath.RemoveListener(CancelIntro);

                if (_playerRootAnimator != null)
                {
                    _playerRootAnimator.enabled = false;
                    _playerRootAnimator = null;
                }
                bossActor.SetActive(false);
                RestorePlayerAnimation();
                ReleasePlayerControl();
            }
            _control = null;
            _player = null;
        }

        protected override void OnDisable()
        {
            if (bossZone == null || timeline == null) return;

            bossZone.OnPlayerEnter -= HandlePlayerEnter;
            bossZone.OnPlayerExit -= CancelIntro;
            timeline.OnCompleted -= CompleteIntro;
            timeline.OnCancelled -= ReleasePlayer;
            CancelIntro();
            base.OnDisable();
        }
    }
}
