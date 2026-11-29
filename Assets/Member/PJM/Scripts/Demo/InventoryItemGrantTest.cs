using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Member.PJM.Scripts.Demo
{
    public sealed class InventoryItemGrantTest : MonoBehaviour, IModule
    {
        [Serializable]
        private struct GrantEntry
        {
            public AbstractItemDataSO item;
            [Min(1)] public int count;
        }

        [SerializeField] private GrantEntry[] items;
        [SerializeField] private bool grantOnStart;
        [SerializeField] private Key grantKey = Key.F8;

        private PlayerInventoryModule _inventory;

        public void Initialize(ModuleOwner owner)
        {
            _inventory = owner.GetModule<PlayerInventoryModule>();
            if (_inventory == null)
                Debug.LogError("테스트 아이템을 지급할 인벤토리 모듈이 없습니다.", this);
        }

        private void Start()
        {
            if (grantOnStart) GrantItems();
        }

        private void Update()
        {
            if (grantKey != Key.None && Keyboard.current != null && Keyboard.current[grantKey].wasPressedThisFrame)
                GrantItems();
        }

        [ContextMenu("테스트 아이템 지급")]
        public void GrantItems()
        {
            if (!Application.isPlaying || _inventory == null || _inventory.ItemDict == null || items == null)
                return;

            foreach (GrantEntry entry in items)
            {
                if (entry.item == null || entry.count <= 0 || entry.item.maxStack <= 0)
                {
                    Debug.LogWarning("아이템과 양수 수량, 유효한 최대 중첩 수를 확인해 주세요.", this);
                    continue;
                }

                if (!_inventory.CanAddItem(entry.item, entry.count))
                {
                    Debug.LogWarning($"인벤토리 공간이 부족해 {entry.item.name} {entry.count}개를 지급하지 못했습니다.", this);
                    continue;
                }

                _inventory.AddItem(entry.item, entry.count);
                Debug.Log($"테스트 아이템 지급: {entry.item.name} {entry.count}개", this);
            }
        }
    }
}
