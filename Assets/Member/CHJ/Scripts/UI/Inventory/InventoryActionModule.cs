using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 플레이어에 붙인다. 아이템 장착과 버리기 규칙을 맡는다.
    public class InventoryActionModule : MonoBehaviour, IModule, IInventoryModel
    {
        [SerializeField, Tooltip("InventoryUI와 같은 채널")] private GameEventChannelSO playerChannel;

        private PlayerInventoryModule _inventory;
        private PlayerWeaponHolder _weaponHolder;
        private PlayerArmorHolder _armorHolder;

        // 같은 장비가 여럿일 때 장착한 칸
        private readonly Dictionary<AbstractItemDataSO, InventoryItem> _equippedItems = new();

        public event Action Changed;

        public IEnumerable<InventoryItem> Items =>
            _inventory.ItemDict.OrderBy(pair => pair.Key).Select(pair => pair.Value);

        public int Capacity => _inventory.MaxInventorySize;

        public void Initialize(ModuleOwner owner)
        {
            _inventory = owner.GetModule<PlayerInventoryModule>();
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
            _armorHolder = owner.GetModule<PlayerArmorHolder>();
            _inventory.OnInventoryChanged += NotifyChanged;
            _weaponHolder.OnWeaponChanged += HandleWeaponChanged;
            _armorHolder.Changed += NotifyChanged;
            playerChannel.AddListener<InventoryRequestEvent>(HandleRequest);
        }

        private void OnDestroy()
        {
            if (_inventory != null) _inventory.OnInventoryChanged -= NotifyChanged;
            if (_weaponHolder != null) _weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
            if (_armorHolder != null) _armorHolder.Changed -= NotifyChanged;
            playerChannel.RemoveListener<InventoryRequestEvent>(HandleRequest);
        }

        public bool IsEquipped(InventoryItem item) =>
            IsWorn(item.ItemData) && GetEquippedItem(item.ItemData) == item;

        public bool CanEquip(InventoryItem item) =>
            item.ItemData is WeaponDataSO or ArmorDataSO && !_weaponHolder.IsCombatLocked;

        // 장착한 장비는 하나 남긴다.
        public int GetRemovableCount(InventoryItem item) =>
            IsEquipped(item) ? item.StackSize - 1 : item.StackSize;

        // 무기가 없으면 맨손, 방어구가 없으면 0과 비교한다.
        public float? GetStatDifference(InventoryItem item)
        {
            if (IsEquipped(item)) return null;
            return item.ItemData switch
            {
                WeaponDataSO weapon => weapon.BaseDamage - (_weaponHolder.CurrentWeaponData is { } held ? held.BaseDamage : 0f),
                ArmorDataSO armor => armor.defense - (_armorHolder.GetArmor(armor.armorType) is { } worn ? worn.defense : 0),
                _ => null
            };
        }

        public void ToggleEquip(InventoryItem item)
        {
            if (!CanEquip(item)) return;
            bool isEquipped = IsEquipped(item);
            if (!isEquipped) _equippedItems[item.ItemData] = item;
            if (item.ItemData is ArmorDataSO armor)
            {
                if (isEquipped) _armorHolder.Unequip(armor);
                else _armorHolder.Equip(armor);
            }
            else if (isEquipped) _weaponHolder.TryUnequipWeapon();
            else _weaponHolder.TryChangeWeapon((WeaponDataSO)item.ItemData);
        }

        public void Remove(InventoryItem item, int count)
        {
            count = Mathf.Min(count, GetRemovableCount(item));
            if (count > 0) _inventory.RemoveAt(item.SlotNumber, count);
        }

        private bool IsWorn(AbstractItemDataSO data) => data is ArmorDataSO armor
            ? _armorHolder.IsEquipped(armor)
            : data == _weaponHolder.CurrentWeaponData;

        // 저장을 불러왔거나 밖에서 장착했으면 기억한 칸이 없어서 첫 칸으로 정한다.
        private InventoryItem GetEquippedItem(AbstractItemDataSO data)
        {
            if (_equippedItems.TryGetValue(data, out InventoryItem item) && _inventory.GetItem(item.SlotNumber) == item)
                return item;
            return _equippedItems[data] = Items.First(other => other.ItemData == data);
        }

        private void HandleRequest(InventoryRequestEvent evt) => evt.Provide(this);
        private void HandleWeaponChanged(WeaponType type) => NotifyChanged();
        private void NotifyChanged() => Changed?.Invoke();
    }
}
