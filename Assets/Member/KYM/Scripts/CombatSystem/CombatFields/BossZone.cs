using System;
using System.Collections.Generic;
using GGMLib.Helpers;
using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using Member.CHJ.Scripts.UI.Alert;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Enemies.Boss;
using Member.KYM.Scripts.Player;
using Member.PJM.Scripts.UI;
using Member.PJM.Scripts.UI.Indicators;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class BossZone : MonoBehaviour, ISaveable
    {
        private PlayerCombatModule _playerCombat; //감지된 플레이어의 전투 태세를 바꾸기 위함
        private PlayerController _player;
        private Collider _playerCollider;
        private BoxCollider _bounds;

        public event Action<PlayerController> OnPlayerEnter;
        public event Action OnPlayerExit;

        [Header("에너미 감지 부분")]
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private UnityEvent onBossDefeated = new();

        [Header("보스 소환")]
        [field: SerializeField, Min(1)] public int BossSpawnCount { get; private set; } = 1;
        [field: SerializeField, Min(0.1f)] public float BossSpawnSpacing { get; private set; } = 3f;

        [Header("인디게이터 관련")]
        [SerializeField] private float showIndicatorDelay;

        [Header("보스전 BGM")]
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO battleMusic;
        [Tooltip("0번은 2페이즈, 1번은 3페이즈 음악입니다. 비워둔 페이즈는 현재 음악을 유지합니다.")]
        [SerializeField] private SoundClipSO[] additionalPhaseMusic = Array.Empty<SoundClipSO>();
        [Tooltip("보스전 BGM을 처음 재생할 때의 블렌딩 시간입니다.")]
        [SerializeField, Min(0f)] private float initialMusicFadeDuration = 2f;
        [Tooltip("페이즈가 바뀌어 다음 BGM으로 전환할 때의 블렌딩 시간입니다.")]
        [FormerlySerializedAs("musicFadeDuration")]
        [SerializeField, Min(0f)] private float phaseMusicFadeDuration = 2f;
        [Tooltip("클리어, 플레이어 사망, 구역 이탈로 보스전이 종료될 때 BGM이 사라지는 시간입니다.")]
        [SerializeField, Min(0f)] private float musicFadeOutDuration = 2f;
        private BossPhaseModule _musicPhases;
        private bool _battleActive;

        private readonly HashSet<AbstractEnemy> _enemies = new();
        public bool IsCleared { get; private set; }
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        public event Action OnCombatCleared;
        
        private void Awake()
        {
            _bounds = GetComponent<BoxCollider>();
            ConfigureTrigger();
        }

        /// <summary>
        /// 리지드바디와 콜라이더의 존재만 보장하기 때문에 값 자동 세팅
        /// </summary>
        private void ConfigureTrigger()
        {
            GetComponent<BoxCollider>().isTrigger = true;
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void Start()
        {
            if (!IsCleared)
                CollectEnemy();
        }

        private void CollectEnemy()
        {
            Vector3 center = transform.TransformPoint(_bounds.center);

            Vector3 scale = transform.lossyScale;
            scale = new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)); //혹시라도 -로 사이즈가 책정되어있을 수 있기 때문에
            
            Vector3 halfExtents =
                Vector3.Scale(_bounds.size * 0.5f, scale);
            
            Collider[] results = Physics.OverlapBox(center, halfExtents, transform.rotation, enemyLayer);

            foreach (Collider result in results)
            {
                AbstractEnemy enemy =
                    result.GetComponentInParent<AbstractEnemy>();

                if (enemy != null)
                    RegisterEnemy(enemy);
            }
        }

        public void RegisterEnemy(AbstractEnemy enemy)
        {
            if (_enemies.Add(enemy))
                enemy.OnDeath.AddListener(HandleEnemyDeath);
        }

        public void PlayBattleMusic()
        {
            if (IsCleared) return;
            _battleActive = true;
            UnsubscribeMusicPhases();
            SubscribeMusicPhases();
            PlayPhaseMusic(_musicPhases != null ? _musicPhases.CurrentPhaseIndex : 0, initialMusicFadeDuration);
        }

        public void PlayBattleMusic(AbstractEnemy boss)
        {
            UnsubscribeMusicPhases();
            _musicPhases = boss.GetModule<BossPhaseModule>();
            PlayBattleMusic();
        }

        public void EndBattle()
        {
            UnsubscribeMusicPhases();
            _playerCombat?.ExitZone(this);
            if (!_battleActive) return;
            _battleActive = false;
            if (soundChannel != null)
                soundChannel.RaiseEvent(BgmEvents.Stop.InitData(musicFadeOutDuration));
        }

        private void HandleMusicPhaseChanged(int index, BossPhaseDataSO phase) => PlayPhaseMusic(index, phaseMusicFadeDuration);

        private void PlayPhaseMusic(int index, float fadeDuration)
        {
            if (!_battleActive || IsCleared || soundChannel == null) return;
            SoundClipSO music = index <= 0 ? battleMusic
                : index <= additionalPhaseMusic.Length ? additionalPhaseMusic[index - 1] : null;
            if (music != null)
                soundChannel.RaiseEvent(BgmEvents.Play.InitData(music, fadeDuration));
        }

        private void OnEnable() => SubscribeMusicPhases();

        private void SubscribeMusicPhases()
        {
            if (_musicPhases != null && _battleActive && !IsCleared)
            {
                _musicPhases.OnPhaseChanged += HandleMusicPhaseChanged;
                _musicPhases.OnTransitionAnimationStarted += HandleMusicPhaseChanged;
            }
        }

        private void UnsubscribeMusicPhases()
        {
            if (_musicPhases != null)
            {
                _musicPhases.OnPhaseChanged -= HandleMusicPhaseChanged;
                _musicPhases.OnTransitionAnimationStarted -= HandleMusicPhaseChanged;
            }
        }

        private void OnDestroy()
        {
            UnsubscribeMusicPhases();
            foreach (AbstractEnemy enemy in _enemies)
            {
                if (enemy != null)
                    enemy.OnDeath.RemoveListener(HandleEnemyDeath);
            }
        }

        private async void HandleEnemyDeath()
        {
            if (IsCleared || _enemies.Count == 0) return;

            foreach (AbstractEnemy enemy in _enemies)
            {
                if (enemy != null && !enemy.IsDead)
                    return;
            }

            IsCleared = true;
            EndBattle();
            OnCombatCleared?.Invoke();
            Refresh();
            
            await Awaitable.WaitForSecondsAsync(showIndicatorDelay);
            IndicatorEvents.GreatEnemyFelled();
            AlertEvents.Show(AlertType.GreatEnemyFelled);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.transform.TryGetComponent<PlayerController>(out PlayerController player))
                return;
            
            Register(other);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!other.transform.TryGetComponent<PlayerController>(out PlayerController player))
                return;
            
            Register(other);
        }

        private void Register(Collider other)
        {
            if (!isActiveAndEnabled) return; //구역이 바활성화되면 좆깜
            if (_player != null && _player.IsDead) return;

            if (_playerCollider == null)
            {
                PlayerController player = other.GetComponentInParent<PlayerController>();
                if (player == null || player.IsDead) return;
                PlayerCombatModule combat = player.GetModule<PlayerCombatModule>(); //걍 가져와도 상관은 없는데 모듈 오너로부터 컴포넌트를 참조하는 방식을 따르기 위함
                if (combat == null) return;
                _playerCombat = combat;
                _player = player;
                _playerCollider = other;
                _player.OnDeath.AddListener(HandlePlayerDeath);
                
                OnPlayerEnter?.Invoke(player);
            }
            // 비활성화 후 구역 내부에서 다시 활성화된 플레이어도 복구한다.
            if (other == _playerCollider && !IsCleared)
                _playerCombat.EnterZone(this);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other == _playerCollider) Unregister();
        }

        private void Unregister()
        {
            EndBattle();
            if (_player != null) _player.OnDeath.RemoveListener(HandlePlayerDeath);
            if (_playerCombat != null)
            {
                OnPlayerExit?.Invoke();
            }
            _playerCombat = null;
            _player = null;
            _playerCollider = null;
            
            //컴뱃과 콜라이더를 재활용할 수도 있겠지만 사망했을 시에는 문제가 되기에 구독해제에서 비워준다.
        }

        private void HandlePlayerDeath() => Unregister();

        private void FixedUpdate()
        {
            if (!_bounds.enabled || _playerCollider == null
                || !_playerCollider.enabled || !_playerCollider.gameObject.activeInHierarchy
                || _playerCombat == null)
                Unregister();
        }

        private void OnDisable()
        {
            Unregister();
        }

        private void OnDrawGizmos()
        {
            BoxCollider bounds = GetComponent<BoxCollider>();
            if (bounds == null) return;
            Matrix4x4 previous = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.25f, 0.1f, 0.7f);
            Gizmos.DrawWireCube(bounds.center, bounds.size);
            Gizmos.matrix = previous;
        }

        #region 세이브 로직

        public string GetSaveData() => IsCleared.ToString();

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool cleared))
                IsCleared = cleared;
        }

        public void Refresh()
        {
            if (IsCleared)
            {
                onBossDefeated.Invoke();
            }
        }

        #endregion
    }
}
