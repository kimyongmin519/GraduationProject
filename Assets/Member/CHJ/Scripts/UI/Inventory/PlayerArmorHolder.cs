using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.ModuleSystems;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 플레이어에 붙인다. 입은 방어구와 그 모델을 맡고, 무기처럼 저장한다.
    public class PlayerArmorHolder : MonoBehaviour, IModule, ISaveable
    {
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [SerializeField, Tooltip("저장할 때 쓰는 아이템 이름표")] private ItemTableSO itemTable;

        // 부위마다 하나씩 입는다.
        private readonly Dictionary<ArmorType, (ArmorDataSO data, List<GameObject> models)> _worn = new();
        private Transform _body;

        public event Action Changed;

        [Serializable]
        private struct ArmorSaveData
        {
            public List<string> Keys;
        }

        public void Initialize(ModuleOwner owner)
        {
            _body = owner.GetModule<PlayerRenderer>().transform;
            // 플레이어가 꺼져 있었으면 저장이 먼저 불러와져 모델이 없다.
            foreach (ArmorDataSO armor in GetWorn()) Equip(armor);
        }

        public bool IsEquipped(ArmorDataSO armor) => GetArmor(armor.armorType) == armor;

        // 그 부위에 입은 방어구. 없으면 null
        public ArmorDataSO GetArmor(ArmorType type) => _worn.TryGetValue(type, out var worn) ? worn.data : null;

        // 그 부위에 입은 모델
        public IReadOnlyList<GameObject> GetModels(ArmorType type) =>
            _worn.TryGetValue(type, out var worn) ? worn.models : Array.Empty<GameObject>();

        public void Equip(ArmorDataSO armor)
        {
            TakeOff(armor.armorType);
            _worn[armor.armorType] = (armor, ArmorAttach.Attach(_body, armor));
            Changed?.Invoke();
        }

        public void Unequip(ArmorDataSO armor)
        {
            if (!IsEquipped(armor)) return;
            TakeOff(armor.armorType);
            Changed?.Invoke();
        }

        public string GetSaveData()
        {
            var data = new ArmorSaveData { Keys = new List<string>() };
            foreach (ArmorDataSO armor in GetWorn())
            {
                if (itemTable.TryGetKey(armor, out string key)) data.Keys.Add(key);
                else Debug.LogWarning($"아이템 테이블에 없어서 입은 방어구를 저장할 수 없습니다: {armor.name}", this);
            }
            return JsonUtility.ToJson(data);
        }

        public void RestoreData(string json)
        {
            ArmorSaveData data = JsonUtility.FromJson<ArmorSaveData>(json);
            if (data.Keys == null) return;

            foreach (ArmorDataSO armor in GetWorn()) Unequip(armor);
            foreach (string key in data.Keys)
            {
                if (itemTable.GetItem(key) is ArmorDataSO armor) Equip(armor);
                else Debug.LogWarning($"저장된 방어구를 찾을 수 없습니다: {key}", this);
            }
        }

        private void TakeOff(ArmorType type)
        {
            if (_worn.Remove(type, out var worn)) ArmorAttach.Remove(worn.models);
        }

        private List<ArmorDataSO> GetWorn() => _worn.Values.Select(worn => worn.data).ToList();
    }
}
