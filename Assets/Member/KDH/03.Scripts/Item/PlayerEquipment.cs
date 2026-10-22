using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
using Action = System.Action;

namespace Member.KDH._03.Scripts.Item
{
    public class PlayerEquipment : MonoBehaviour
    {
        public static PlayerEquipment Instance;
        public static event Action OnEquipmentChanged;

        public WeaponDataSO weapon;
        public ArmorDataSO armor;
        public ArtifactDataSO[] artifacts = new ArtifactDataSO[3];

        private void Awake()
        {
            Instance = this;
        }

        public void Equip(EquipmentItemDataSO item)
        {
            InventoryManager.Instance.RemoveItem(item);

            if (item is WeaponDataSO newWeapon)
            {
                ReturnToInventory(weapon);
                weapon = newWeapon;
            }
            else if (item is ArmorDataSO newArmor)
            {
                ReturnToInventory(armor);
                armor = newArmor;
            }
            else if (item is ArtifactDataSO newArtifact)
            {
                EquipArtifact(newArtifact);
            }

            OnEquipmentChanged?.Invoke();
        }

        public void Unequip(EquipmentItemDataSO item)
        {
            if (item == weapon)
                weapon = null;
            else if (item == armor)
                armor = null;
            else
            {
                for (int i = 0; i < artifacts.Length; i++)
                {
                    if (artifacts[i] == item)
                        artifacts[i] = null;
                }
            }

            ReturnToInventory(item);
            OnEquipmentChanged?.Invoke();
        }

        public bool IsEquipped(AbstractItemDataSO item)
        {
            if (item == weapon || item == armor)
                return true;

            for (int i = 0; i < artifacts.Length; i++)
            {
                if (artifacts[i] == item)
                    return true;
            }

            return false;
        }

        private void EquipArtifact(ArtifactDataSO newArtifact)
        {
            for (int i = 0; i < artifacts.Length; i++)
            {
                if (artifacts[i] == null)
                {
                    artifacts[i] = newArtifact;
                    return;
                }
            }

            ReturnToInventory(artifacts[0]);
            artifacts[0] = newArtifact;
        }

        private void ReturnToInventory(EquipmentItemDataSO item)
        {
            if (item != null)
                InventoryManager.Instance.AddItem(item);
        }
    }
}
