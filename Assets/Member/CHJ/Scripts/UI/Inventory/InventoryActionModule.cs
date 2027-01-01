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

        private AbstractInventory _inventory;
        private PlayerWeaponHolder _weaponHolder;
        private PlayerArmorHolder _armorHolder;

        public event Action Changed;

        public IEnumerable<InventoryItem> Items =>
            _inventory.ItemDict.OrderBy(pair => pair.Key).Select(pair => pair.Value);

        public void Initialize(ModuleOwner owner)
        {
            _inventory = owner.GetModule<AbstractInventory>();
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

        public bool IsEquipped(InventoryItem item) => item.ItemData is ArmorDataSO armor
            ? _armorHolder.IsEquipped(armor)
            : item.ItemData == _weaponHolder.CurrentWeaponData;

        public bool CanEquip(InventoryItem item) =>
            item.ItemData is WeaponDataSO or ArmorDataSO && !_weaponHolder.IsCombatLocked;

        // 장착한 장비는 하나 남긴다.
        public int GetRemovableCount(InventoryItem item)
        {
            if (!IsEquipped(item)) return item.StackSize;
            int total = _inventory.GetItems(item.ItemData).Sum(other => other.StackSize);
            return Mathf.Min(item.StackSize, total - 1);
        }

        public void ToggleEquip(InventoryItem item)
        {
            if (!CanEquip(item)) return;
            bool isEquipped = IsEquipped(item);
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

        private void HandleRequest(InventoryRequestEvent evt) => evt.Provide(this);
        private void HandleWeaponChanged(WeaponType type) => NotifyChanged();
        private void NotifyChanged() => Changed?.Invoke();
    }
}
