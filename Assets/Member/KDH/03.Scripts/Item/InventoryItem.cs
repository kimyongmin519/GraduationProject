using Member.KDH._03.Scripts.Item.DataSO;

namespace Member.KDH._03.Scripts.Item
{
    [System.Serializable]
    public class InventoryItem
    {
        public AbstractItemDataSO itemData;
        public int count;

        public InventoryItem(AbstractItemDataSO itemData, int count)
        {
            this.itemData = itemData;
            this.count = count;
        }
    }
}
