using UnityEngine;

namespace Member.KDH._03.Scripts.Item.DataSO
{
    public abstract class AbstractItemDataSO : Member.KYM.Scripts.CombatSystem.ItemSystem.AbstractItemDataSO
    {
        protected AbstractItemDataSO()
        {
            maxStack = 99;
        }

        public string itemName
        {
            get => AssetName;
            set => AssetName = value;
        }

        public Sprite icon
        {
            get => ItemIcon;
            set => ItemIcon = value;
        }

        public string description
        {
            get => Description;
            set => Description = value;
        }
    }
}
