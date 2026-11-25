using System.Collections.Generic;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    [CreateAssetMenu(fileName = "PlayerInventoryData", menuName = "PJM/Player Inventory Data")]
    public class PlayerInventoryDataSO : ScriptableObject
    {
        [SerializeField] private List<AbstractItemDataSO> items = new();
        public IReadOnlyList<AbstractItemDataSO> Items => items;

        internal void ReplaceItems(IEnumerable<AbstractItemDataSO> source)
        {
            items.Clear();
            items.AddRange(source);
        }
    }
}
