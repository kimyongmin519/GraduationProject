using System;
using System.Collections.Generic;
using GGMLib.Helpers;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Player;
using Member.PJM.Scripts.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class BossZone : MonoBehaviour, ISaveable
    {
        private PlayerCombatModule _playerCombat; //감지된 플레이어의 전투 태세를 바꾸기 위함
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

        private void OnDestroy()
        {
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
            // 전투 상태와 무기 교체 잠금만 해제.
            _playerCombat?.ExitZone(this);
            OnCombatCleared?.Invoke();
            Refresh();
            
            await Awaitable.WaitForSecondsAsync(showIndicatorDelay);
            IndicatorEvents.GreatEnemyFelled();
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

            if (_playerCollider == null)
            {
                PlayerController player = other.GetComponentInParent<PlayerController>();
                if (player == null) return;
                PlayerCombatModule combat = player.GetModule<PlayerCombatModule>(); //걍 가져와도 상관은 없는데 모듈 오너로부터 컴포넌트를 참조하는 방식을 따르기 위함
                if (combat == null) return;
                _playerCombat = combat;
                _playerCollider = other;
                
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
            if (_playerCombat != null)
            {
                _playerCombat.ExitZone(this);
                OnPlayerExit?.Invoke();
            }
            _playerCombat = null;
            _playerCollider = null;
            
            //컴뱃과 콜라이더를 재활용할 수도 있겠지만 사망했을 시에는 문제가 되기에 구독해제에서 비워준다.
        }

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
