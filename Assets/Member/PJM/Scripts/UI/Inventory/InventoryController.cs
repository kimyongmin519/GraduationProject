using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Inventory
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class InventoryController : MonoBehaviour, IModule
    {
        [SerializeField] private GameEventChannelSO eventChannel;
        private PlayerInventoryModule _inventory;
        private PlayerWeaponHolder _weaponHolder;
        private PlayerController _player;
        private int _selected = -1;
        private bool _open;
        private GameObject _requestOwner;
        private bool _initialized;
        private bool _listening;
        private readonly HashSet<AbstractItemDataSO> _tutorialItems = new();

        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            _inventory = owner.GetModule<PlayerInventoryModule>();
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
            _initialized = true;
            if (_player == null || _inventory == null)
                Debug.LogError("인벤토리 컨트롤러에 플레이어 또는 인벤토리 모듈이 없습니다.", this);
            Subscribe();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void Subscribe()
        {
            if (!_initialized || !isActiveAndEnabled || _listening || eventChannel == null) return;
            eventChannel.AddListener<InventoryRequest>(HandleRequest);
            eventChannel.AddListener<InventoryTutorialHighlightChanged>(HandleTutorialHighlight);
            _listening = true;
            eventChannel.RaiseEvent(new InventoryTutorialHighlightSyncRequested());
        }

        private void OnDisable()
        {
            if (_listening && eventChannel != null)
            {
                eventChannel.RemoveListener<InventoryRequest>(HandleRequest);
                eventChannel.RemoveListener<InventoryTutorialHighlightChanged>(HandleTutorialHighlight);
            }
            _listening = false;
            _tutorialItems.Clear();
            Close();
        }

        private void HandleRequest(InventoryRequest request)
        {
            if (request.Owner == null) return;
            if (_open && request.Owner != _requestOwner) return;
            if (!_open && request.Action != InventoryAction.Open) return;
            switch (request.Action)
            {
                case InventoryAction.Open: Open(request.Owner); break;
                case InventoryAction.Close: Close(); break;
                case InventoryAction.Select:
                    if (!_open || _inventory == null) return;
                    _selected = _inventory.GetItem(request.Slot) != null ? request.Slot : -1;
                    Publish();
                    break;
                case InventoryAction.Equip: Equip(); break;
                case InventoryAction.Remove: Remove(request.Count); break;
            }
        }

        private void Open(GameObject requestOwner)
        {
            if (_open) return;
            
            if (_player == null || _inventory == null || _inventory.ItemDict == null)
            {
                Debug.LogWarning("인벤토리에 연결된 플레이어가 없습니다.", this);
                return;
            }
            
            _inventory.OnInventoryChanged += Publish;
            if (_weaponHolder != null)
                _weaponHolder.OnWeaponChanged += HandleWeaponChanged;
            
            _requestOwner = requestOwner;
            _selected = -1;
            _open = true;
            
            if (_player.PlayerInput != null)
                _player.PlayerInput.SetInputRestriction(this, PlayerInputMask.None);
            
            Publish();
        }

        private void Close()
        {
            if (!_open) return;
            _open = false;
            
            if (_player != null && _player.PlayerInput != null)
                _player.PlayerInput.ClearInputRestriction(this);
            
            Publish();
            if (_inventory != null)
                _inventory.OnInventoryChanged -= Publish;
            if (_weaponHolder != null)
                _weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
            _selected = -1;
            _requestOwner = null;
        }

        private void HandleWeaponChanged(WeaponType type) => Publish();

        private void HandleTutorialHighlight(InventoryTutorialHighlightChanged change)
        {
            if (change.Item == null) return;
            bool changed = change.Highlight ? _tutorialItems.Add(change.Item) : _tutorialItems.Remove(change.Item);
            if (changed && _open) Publish();
        }

        private void Equip()
        {
            if (!_open || _inventory == null || _weaponHolder == null)
                return;
            if (_inventory.GetItem(_selected)?.ItemData is not WeaponDataSO weapon)
                return;
            if (weapon.WeaponType != WeaponType.Hand && weapon.WeaponPrefab == null)
            {
                Debug.LogWarning("무기 프리팹이 없습니다.", this);
                return;
            }
            
            bool success = _weaponHolder.CurrentWeaponData == weapon
                ? _weaponHolder.TryUnequipWeapon() : _weaponHolder.TryChangeWeapon(weapon);
            
            if (!success)
                Debug.LogWarning("현재 무기를 변경할 수 없습니다.", this);
            else if (_weaponHolder.CurrentWeaponData == weapon)
            {
                _tutorialItems.Remove(weapon);
                eventChannel.RaiseEvent(new InventoryTutorialItemInteracted(weapon));
            }
            
            Publish();
        }

        private void Remove(int count)
        {
            if (!_open || _inventory == null || count <= 0)
                return;
            
            InventoryItem item = _inventory.GetItem(_selected);
            if (item == null) return;
            int max = item.StackSize;
            if (_weaponHolder != null && item.ItemData == _weaponHolder.CurrentWeaponData)
                max--;
            count = Mathf.Min(count, max);
            if (count > 0) _inventory.RemoveAt(_selected, count);
        }

        private void Publish()
        {
            if (eventChannel == null) return;
            var items = new List<InventorySlotData>();
            if (_inventory != null && _inventory.ItemDict != null)
            {
                foreach (var pair in _inventory.ItemDict.OrderBy(pair => pair.Key))
                    if (pair.Value != null && pair.Value.ItemData != null)
                        items.Add(new InventorySlotData(pair.Key, pair.Value.ItemData, pair.Value.StackSize,
                            _tutorialItems.Contains(pair.Value.ItemData)));
            }
            InventoryItem selected = _selected >= 0 && _inventory != null ? _inventory.GetItem(_selected) : null;
            if (selected == null) _selected = -1;
            bool equipped = selected != null && _weaponHolder != null && selected.ItemData == _weaponHolder.CurrentWeaponData;
            bool canEquip = selected?.ItemData is WeaponDataSO && _weaponHolder != null && !_weaponHolder.IsCombatLocked;
            eventChannel.RaiseEvent(new InventoryStateChanged(_requestOwner, items, _inventory != null ? _inventory.MaxInventorySize : 0,
                _selected, _open, canEquip, equipped));
        }
    }
}
