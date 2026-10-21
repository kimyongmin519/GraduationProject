using System.Collections.Generic;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.UI
{
    public class TestInventory : MonoBehaviour
    {
        public List<AbstractItemDataSO> testItemDatas;

        private void Start()
        {
            for (int i = 0; i < testItemDatas.Count; i++)
            {
                InventoryManager.Instance.AddItem(testItemDatas[i]);
            }
        }
    }
}
