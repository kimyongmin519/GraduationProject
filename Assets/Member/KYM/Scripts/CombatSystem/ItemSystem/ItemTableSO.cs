using GGMLib.DatabaseSystem.Runtime;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.ItemSystem
{
    [CreateAssetMenu(fileName = "Item table", menuName = "Combat/Item Table", order = 31)]
    public class ItemTableSO : ScriptableObject
    {
        [field: SerializeField] public string TableName { get; private set; }
        [field: SerializeField] public IndexedAsset[] AssetList { get; private set; } 
    }
}