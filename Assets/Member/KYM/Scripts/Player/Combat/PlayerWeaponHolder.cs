using System;
using GGMLib.Helpers;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KDH._03.Scripts.Item;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.PJM.Scripts.Combat;
using Member.PJM.Scripts.Demo;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerWeaponHolder : AbstractWeaponHolder, IWeaponAttackProvider, IAfterInitModule, ISaveable
    {
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [SerializeField] private ItemTableSO itemTable;
        [SerializeField] private WeaponDataSO handWeapon;
        [Tooltip("에디터 플레이 중 값을 변경하면 무기 교체를 시도합니다. 전투 중 교체 제한은 유지됩니다.")]
        [SerializeField] private WeaponDataSO initWeapon;
        [SerializeField] private Transform weaponRoot;
        [Tooltip("맨손 판정 순서입니다. 0번은 왼손, 1번은 오른손입니다.")]
        [SerializeField] private Collider[] handColliders = new Collider[2];
        public WeaponDataSO CurrentWeaponData { get; private set; }
        public AbstractPlayerWeapon CurrentEquipWeapon { get; private set; }
        private AnimationTrailTrigger _trailTrigger;
        private PlayerEquipment _equipment; //후에 수정, 만약에 없다면 아래에서 예외처리함.
        private WeaponSweepHitDetector _hitDetector;
        private PlayerAttackHandler _attackHandler;
        private GameEventChannelSO _playerChannel;
        private WeaponDataSO _loadedWeapon;

        [Serializable]
        private struct EquipmentSaveData
        {
            public string WeaponKey;
        }
            
#if UNITY_EDITOR
        private WeaponDataSO _lastInspectorWeapon; //나중에 수정해야한다.
#endif

        public event Action<WeaponType> OnWeaponChanged;
        public bool IsCombatLocked { get; private set; }

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _equipment = owner.GetModule<PlayerEquipment>(); //없어도 상관없음 (후에 구조 수정)
            _trailTrigger = _owner.GetModule<AnimationTrailTrigger>();
            _hitDetector = owner.GetModule<WeaponSweepHitDetector>();
            _attackHandler = owner.GetModule<PlayerAttackHandler>();
            _playerChannel = owner.GetModule<PlayerData>()?.PlayerChannel;
        }
        
        public void AfterInit()
        {
            _playerChannel.AddListener<PlayerEquipItemEvent>(HandleEquipItem);
            /*if (_equipment != null)
            {
                _equipment.
            }*/
        }

        private void HandleEquipItem(PlayerEquipItemEvent evt)
        {
            if (evt.ItemData is WeaponDataSO weaponData)
                TryChangeWeapon(weaponData);
        }

        private void OnDestroy()
        {
            if (_playerChannel != null)
                _playerChannel.RemoveListener<PlayerEquipItemEvent>(HandleEquipItem);
        }

        // 전투 판정 시스템에서 전투 시작/종료 시 호출한다. 스킬 종료로 해제하지 않는다.
        public void SetCombatLocked(bool locked) => IsCombatLocked = locked;
        
        
        public bool TryGetAttack(WeaponAttackType type, out WeaponAttackSelection selection)
        {
            selection = default;
            if (CurrentWeaponData == null) return false;

            WeaponDataSO data = CurrentWeaponData;
            if (!data.TryGetAttack(type, out WeaponAttackDataSO attack)) return false;
            selection = new WeaponAttackSelection(data, data.BaseDamage, data.BaseAttackStrength, attack);
            return true;
        }

        public bool TryChangeWeapon(WeaponDataSO data)
        {
            if (IsCombatLocked) return false;
            ChangeWeapon(data);
            return true;
        }

        private void ChangeWeapon(WeaponDataSO data)
        {
            data ??= handWeapon;

            // 맨손은 공격 데이터만 장착하고, 별도의 모델은 생성하지 않음.
            AbstractPlayerWeapon weapon = null;
            if (data.WeaponType != WeaponType.Hand)
            {
                weapon = Instantiate(data.WeaponPrefab, weaponRoot);
                weapon.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                weapon.Initialize(data);
            }

            _attackHandler?.ClearAttack();
            if (CurrentEquipWeapon != null)
            {
                CurrentEquipWeapon.gameObject.SetActive(false);
                Destroy(CurrentEquipWeapon.gameObject);
            }

            CurrentWeaponData = data;
            _loadedWeapon = null;
            CurrentEquipWeapon = weapon;
            if (weapon != null) weapon.gameObject.SetActive(true);
            
            if (_trailTrigger != null) //트레일 트리거가 있을 때만
            {
                WeaponTrail trail = weapon != null
                    ? weapon.GetComponentInChildren<WeaponTrail>(true)
                    : null;
                _trailTrigger.SetWeaponTrail(trail);
            }

            if (_hitDetector != null)
            {
                if (data.WeaponType == WeaponType.Hand)
                    _hitDetector.SetSourceColliders(handColliders);
                else
                    _hitDetector.SetSourceCollider(weapon.GetComponentInChildren<Collider>(true));
            }
            OnWeaponChanged?.Invoke(data.WeaponType);
        }

        public string GetSaveData()
        {
            WeaponDataSO weapon = CurrentWeaponData ?? _loadedWeapon ?? initWeapon ?? handWeapon;
            var data = new EquipmentSaveData { WeaponKey = string.Empty };
            if (weapon != null && weapon.WeaponType != WeaponType.Hand)
            {
                if (itemTable.TryGetKey(weapon, out string key)) data.WeaponKey = key;
                else Debug.LogWarning($"아이템 테이블에 등록되지 않아 장착 무기를 저장할 수 없습니다: {weapon.name}", this);
            }
            return JsonUtility.ToJson(data);
        }

        public void RestoreData(string json)
        {
            EquipmentSaveData data = JsonUtility.FromJson<EquipmentSaveData>(json);
            _loadedWeapon = string.IsNullOrEmpty(data.WeaponKey)
                ? handWeapon : itemTable.GetItem(data.WeaponKey) as WeaponDataSO;
            if (_loadedWeapon == null)
            {
                Debug.LogWarning($"저장된 무기를 찾을 수 없어 맨손으로 복원합니다: {data.WeaponKey}", this);
                _loadedWeapon = handWeapon;
            }

            // 저장 복원은 전투 중 교체 제한과 별개로 적용한다.
            if (_owner != null) ChangeWeapon(_loadedWeapon);
        }

        private void Start()
        {
#if UNITY_EDITOR
            _lastInspectorWeapon = initWeapon;
#endif
            if (CurrentWeaponData == null)
            {
                if (_loadedWeapon != null) ChangeWeapon(_loadedWeapon);
                else TryChangeWeapon(initWeapon);
            }
        }

#if UNITY_EDITOR
        // 임시 테스트: 오브젝트 생성과 제거는 OnValidate 대신 플레이 루프에서 처리한다.
        private void Update()
        {
            if (_lastInspectorWeapon == initWeapon) return;
            _lastInspectorWeapon = initWeapon;

            if (!TryChangeWeapon(initWeapon))
                Debug.LogWarning("전투 중에는 테스트 무기도 교체할 수 없습니다.", this);
        }
#endif

        public bool TryUnequipWeapon() => TryChangeWeapon(handWeapon);
    }
}
