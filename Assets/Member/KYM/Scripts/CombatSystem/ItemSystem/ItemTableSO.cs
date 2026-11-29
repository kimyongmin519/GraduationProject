using GGMLib.DatabaseSystem.Runtime;
using UnityEngine;
using System;

namespace Member.KYM.Scripts.CombatSystem.ItemSystem
{
    [CreateAssetMenu(fileName = "Item table", menuName = "KymSO/Combat/Item Table", order = 31)]
    public class ItemTableSO : ScriptableObject
    {
        [field: SerializeField] public string TableName { get; private set; }
        [field: SerializeField] public IndexedAsset[] AssetList { get; private set; } 
        [SerializeField] private SaveEntry[] saveEntries = Array.Empty<SaveEntry>();

        [Serializable]
        public struct SaveEntry
        {
            public string Key;
            public AbstractItemDataSO ItemData;
        }

        public bool TryGetKey(AbstractItemDataSO item, out string key)
        {
            foreach (SaveEntry entry in saveEntries)
            {
                if (entry.ItemData != item || string.IsNullOrEmpty(entry.Key)) continue;
                key = entry.Key;
                return true;
            }

            key = null;
            return false;
        }

        public AbstractItemDataSO GetItem(string key)
        {
            foreach (SaveEntry entry in saveEntries)
                if (entry.Key == key) return entry.ItemData;
            return null;
        }
    }
}
