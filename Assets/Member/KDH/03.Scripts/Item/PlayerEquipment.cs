using Member.KDH._03.Scripts.Item.DataSO;
using System;
using System.Collections;
using System.Collections.Generic;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KDH._03.Scripts.Item
{
    [DefaultExecutionOrder(-100)]
    public class PlayerEquipment : MonoBehaviour
    {
        public static PlayerEquipment Instance;
        public static event Action<EquipmentItemDataSO, EquipmentItemDataSO> OnEquipmentChanged;

        public WeaponDataSO weapon;
        public ArmorDataSO helmet;
        public ArmorDataSO armor;
        public ArmorDataSO boots;

        private PlayerWeaponHolder weaponHolder;
        private Transform playerBody;
        private List<GameObject> helmetObjects = new List<GameObject>();
        private List<GameObject> armorObjects = new List<GameObject>();
        private List<GameObject> bootsObjects = new List<GameObject>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            Instance = null;
            OnEquipmentChanged = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            FindPlayer();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(SetupNewPlayer());
        }

        private IEnumerator SetupNewPlayer()
        {
            yield return null;

            FindPlayer();

            if (weapon != null)
                ChangeWeapon();

            ChangeArmor(ArmorType.Helmet);
            ChangeArmor(ArmorType.Armor);
            ChangeArmor(ArmorType.Boots);
        }

        private void FindPlayer()
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player == null)
                return;

            weaponHolder = player.GetComponentInChildren<PlayerWeaponHolder>();
            playerBody = player.transform;
        }

        public void Equip(EquipmentItemDataSO item)
        {
            InventoryManager.Instance.RemoveItem(item);

            EquipmentItemDataSO oldItem = null;

            if (item is WeaponDataSO newWeapon)
            {
                oldItem = weapon;
                weapon = newWeapon;
                ChangeWeapon();
            }
            else if (item is ArmorDataSO newArmor)
            {
                oldItem = GetArmor(newArmor.armorType);
                SetArmor(newArmor.armorType, newArmor);
                ChangeArmor(newArmor.armorType);
            }

            ReturnToInventory(oldItem);
            OnEquipmentChanged?.Invoke(item, oldItem);
        }

        public void Unequip(EquipmentItemDataSO item)
        {
            if (item == weapon)
            {
                weapon = null;
                ChangeWeapon();
            }
            else if (item is ArmorDataSO oldArmor && GetArmor(oldArmor.armorType) == oldArmor)
            {
                SetArmor(oldArmor.armorType, null);
                ChangeArmor(oldArmor.armorType);
            }

            ReturnToInventory(item);
            OnEquipmentChanged?.Invoke(null, item);
        }

        public bool IsEquipped(AbstractItemDataSO item)
        {
            if (item == null)
                return false;

            return item == weapon || item == helmet || item == armor || item == boots;
        }

        public ArmorDataSO GetArmor(ArmorType type)
        {
            if (type == ArmorType.Helmet)
                return helmet;

            if (type == ArmorType.Boots)
                return boots;

            return armor;
        }

        private void SetArmor(ArmorType type, ArmorDataSO newArmor)
        {
            if (type == ArmorType.Helmet)
                helmet = newArmor;
            else if (type == ArmorType.Boots)
                boots = newArmor;
            else
                armor = newArmor;
        }

        private List<GameObject> GetArmorObjects(ArmorType type)
        {
            if (type == ArmorType.Helmet)
                return helmetObjects;

            if (type == ArmorType.Boots)
                return bootsObjects;

            return armorObjects;
        }

        private void ChangeWeapon()
        {
            if (!weaponHolder.TryChangeWeapon(weapon))
                Debug.LogWarning("전투 중이라 무기를 바꿀 수 없음");
        }

        private void ChangeArmor(ArmorType type)
        {
            List<GameObject> objects = GetArmorObjects(type);
            ArmorAttach.Remove(objects);
            objects.AddRange(ArmorAttach.Attach(playerBody, GetArmor(type)));
        }

        private void ReturnToInventory(EquipmentItemDataSO item)
        {
            if (item != null)
                InventoryManager.Instance.AddItem(item);
        }
    }
}
