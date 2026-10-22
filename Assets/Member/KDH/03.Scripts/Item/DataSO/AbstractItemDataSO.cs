using UnityEngine;

namespace Member.KDH._03.Scripts.Item.DataSO
{
    public abstract class AbstractItemDataSO : ScriptableObject
    {
        [Header("아이템 정보")]
        public string itemName;
        public Sprite icon;
        [TextArea]
        public string description;
        public int maxStack = 99;
    }
}
