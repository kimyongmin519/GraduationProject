using System;
using System.Collections.Generic;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    [Serializable]
    public class ShopEntry
    {
        public AbstractItemDataSO item;
        public int price = 100;
    }

    [CreateAssetMenu(fileName = "New Shop", menuName = "Item/Shop")]
    public class ShopDataSO : ScriptableObject
    {
        public string shopName = "상인";
        public string shopDescription = "물건을 사고 팔 수 있다.";
        public List<ShopEntry> entries = new List<ShopEntry>();
    }
}
