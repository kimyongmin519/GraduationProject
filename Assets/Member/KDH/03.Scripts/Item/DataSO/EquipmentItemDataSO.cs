namespace Member.KDH._03.Scripts.Item.DataSO
{
    public abstract class EquipmentItemDataSO : AbstractItemDataSO
    {
        private void OnValidate()
        {
            maxStack = 1;
        }
    }
}
