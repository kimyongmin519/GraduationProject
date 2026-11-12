using Member.KDH._03.Scripts.Item.DataSO;
using System;
using System.Collections;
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
        public ArmorDataSO armor;
        public ArtifactDataSO[] artifacts = new ArtifactDataSO[3];
        public string armorBoneName = "mixamorig:Spine2";

        private PlayerWeaponHolder weaponHolder;
        private Transform armorBone;
        private GameObject armorObject;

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

            ChangeArmor();
        }

        private void FindPlayer()
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player == null)
                return;

            weaponHolder = player.GetComponentInChildren<PlayerWeaponHolder>();

            foreach (Transform child in player.GetComponentsInChildren<Transform>())
            {
                if (child.name == armorBoneName)
                    armorBone = child;
            }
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
                oldItem = armor;
                armor = newArmor;
                ChangeArmor();
            }
            else if (item is ArtifactDataSO newArtifact)
            {
                oldItem = EquipArtifact(newArtifact);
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
            else if (item == armor)
            {
                armor = null;
                ChangeArmor();
            }
            else
            {
                for (int i = 0; i < artifacts.Length; i++)
                {
                    if (artifacts[i] == item)
                        artifacts[i] = null;
                }
            }

            ReturnToInventory(item);
            OnEquipmentChanged?.Invoke(null, item);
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

        private ArtifactDataSO EquipArtifact(ArtifactDataSO newArtifact)
        {
            for (int i = 0; i < artifacts.Length; i++)
            {
                if (artifacts[i] == null)
                {
                    artifacts[i] = newArtifact;
                    return null;
                }
            }

            ArtifactDataSO oldArtifact = artifacts[0];
            artifacts[0] = newArtifact;
            return oldArtifact;
        }

        private void ChangeWeapon()
        {
            if (!weaponHolder.TryChangeWeapon(weapon))
                Debug.LogWarning("전투 중이라 무기를 바꿀 수 없음");
        }

        private void ChangeArmor()
        {
            if (armorObject != null)
                Destroy(armorObject);

            if (armor == null || armor.armorPrefab == null)
                return;

            armorObject = Instantiate(armor.armorPrefab, armorBone);
            armorObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        private void ReturnToInventory(EquipmentItemDataSO item)
        {
            if (item != null)
                InventoryManager.Instance.AddItem(item);
        }
    }
}
