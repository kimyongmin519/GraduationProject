using System.Collections.Generic;
using System.Linq;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;
using ConsumableItemDataSO = Member.KDH._03.Scripts.Item.DataSO.ConsumableItemDataSO;
using ArtifactDataSO = Member.KDH._03.Scripts.Item.DataSO.ArtifactDataSO;
using Member.PJM.Scripts.Actor;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI
{
    public sealed class PlayerInventoryUI : MonoBehaviour
    {
        private enum Category { All, Weapon, Armor }
        private sealed class SlotView
        {
            public GameObject Object;
            public Image Icon;
            public TMP_Text Amount;
            public int SlotIndex = -1;
        }

        private readonly List<SlotView> _slots = new();
        private AbstractInventory _inventory;
        private int _capacity;
        private PlayerController _player;
        private CanvasFadeTarget _canvas;
        private GameObject _panel;
        private Transform _content;
        private GameObject _slotTemplate;
        private Image _previewIcon;
        private TMP_Text _previewName;
        private TMP_Text _previewDescription;
        private GameObject _actions;
        private GameObject _amountPanel;
        private GameObject _interactHint;
        private Button _equipButton;
        private Button _consumeButton;
        private Button _removeButton;
        private TMP_Text _equipLabel;
        private TMP_Text _amountLabel;
        private TMP_Text _amountTitle;
        private Slider _amountSlider;
        private PlayerWeaponHolder _weaponHolder;
        private HealthModule _health;
        private bool _consuming;
        private Category _category;
        private int _selectedSlot = -1;
        private bool _openedCanvas;

        private void Awake()
        {
            _canvas = GetComponent<CanvasFadeTarget>();
            _panel = transform.Find("MainContainer/Inventory").gameObject;
            Transform main = _panel.transform.Find("MainContainer");
            _content = main.Find("Inv/Scroll View/Viewport/Content");
            _slotTemplate = _content.Find("Slot").gameObject;
            _slotTemplate.SetActive(false);
            _previewIcon = main.Find("Preview/IconBG/Icon").GetComponent<Image>();
            _previewName = main.Find("Preview/Name").GetComponent<TMP_Text>();
            _previewDescription = main.Find("Preview/Desc").GetComponent<TMP_Text>();
            _amountPanel = main.Find("Consume").gameObject;
            _actions = main.Find("Interact").gameObject;
            _interactHint = main.Find("Preview/InteractPanel").gameObject;
            _equipButton = _actions.transform.Find("EquipBtn").GetComponent<Button>();
            _consumeButton = _actions.transform.Find("ConsumeBtn").GetComponent<Button>();
            _removeButton = _actions.transform.Find("RemoveBtn").GetComponent<Button>();
            _equipLabel = _equipButton.transform.Find("BtnText").GetComponent<TMP_Text>();
            _amountTitle = _amountPanel.transform.Find("HowManyText").GetComponent<TMP_Text>();
            _amountLabel = _amountPanel.transform.Find("AmountText").GetComponent<TMP_Text>();
            _amountSlider = _amountPanel.transform.Find("Slider").GetComponent<Slider>();
            _amountSlider.wholeNumbers = true;
            _amountSlider.onValueChanged.AddListener(UpdateAmountLabel);
            _amountPanel.transform.Find("ApplyBtn").GetComponent<Button>().onClick.AddListener(ApplyAmount);
            _equipButton.onClick.AddListener(ToggleWeapon);
            _consumeButton.onClick.AddListener(() => ChooseAmount(true));
            _removeButton.onClick.AddListener(() => ChooseAmount(false));
            _amountPanel.SetActive(false);
            _actions.SetActive(false);
            _interactHint.SetActive(false);
            main.Find("Inv/Categories/All").GetComponent<Button>().onClick.AddListener(ShowAll);
            main.Find("Inv/Categories/Weap").GetComponent<Button>().onClick.AddListener(ShowWeapons);
            main.Find("Inv/Categories/Arm").GetComponent<Button>().onClick.AddListener(ShowArmor);
            _panel.SetActive(false);
        }

        private void OnEnable() => SceneManager.sceneLoaded += HandleSceneLoaded;

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Close();
            Bind(null);
            BindWeaponHolder(null);
            BindHealth(null);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                if (_panel.activeSelf) Close();
                else Open();
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Close();
            Bind(null);
            BindWeaponHolder(null);
            BindHealth(null);
        }

        private void Open()
        {
            _player = FindFirstObjectByType<PlayerController>();
            PlayerInventoryModule inventory = _player != null ? _player.GetModule<PlayerInventoryModule>() : null;
            BindWeaponHolder(_player != null ? _player.GetModule<PlayerWeaponHolder>() : null);
            BindHealth(_player != null ? _player.GetModule<HealthModule>() : null);
            _capacity = inventory != null ? inventory.MaxInventorySize : 0;
            Bind(inventory);
            if (_inventory == null)
            {
                Debug.LogWarning("플레이어 인벤토리를 찾을 수 없습니다.", this);
                return;
            }

            _openedCanvas = _canvas != null && !_canvas.IsVisible;
            if (_openedCanvas) _canvas.SetVisible(true);
            _panel.SetActive(true);
            if (_player.PlayerInput != null) _player.PlayerInput.SetPlayerControl(false, false);
            Refresh();
        }

        private void Close()
        {
            if (_panel == null || !_panel.activeSelf) return;
            _panel.SetActive(false);
            _amountPanel.SetActive(false);
            if (_player != null && _player.PlayerInput != null) _player.PlayerInput.SetPlayerControl(true);
            if (_openedCanvas && _canvas != null) _canvas.SetVisible(false);
            _openedCanvas = false;
        }

        private void Bind(AbstractInventory inventory)
        {
            if (_inventory == inventory) return;
            if (_inventory != null) _inventory.OnInventoryChanged -= Refresh;
            _inventory = inventory;
            if (_inventory != null) _inventory.OnInventoryChanged += Refresh;
        }

        private void BindWeaponHolder(PlayerWeaponHolder holder)
        {
            if (_weaponHolder == holder) return;
            if (_weaponHolder != null) _weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
            _weaponHolder = holder;
            if (_weaponHolder != null) _weaponHolder.OnWeaponChanged += HandleWeaponChanged;
        }

        private void HandleWeaponChanged(WeaponType type)
        {
            if (_inventory != null && _inventory.ItemDict != null) UpdatePreview();
        }

        private void BindHealth(HealthModule health)
        {
            if (_health == health) return;
            if (_health != null) _health.OnHealthChanged -= HandleHealthChanged;
            _health = health;
            if (_health != null) _health.OnHealthChanged += HandleHealthChanged;
        }

        private void HandleHealthChanged(float current, float maximum)
        {
            if (_inventory != null && _inventory.ItemDict != null) UpdatePreview();
        }

        private void ShowAll() { _category = Category.All; _selectedSlot = -1; _amountPanel.SetActive(false); Refresh(); }
        private void ShowWeapons() { _category = Category.Weapon; _selectedSlot = -1; _amountPanel.SetActive(false); Refresh(); }
        private void ShowArmor() { _category = Category.Armor; _selectedSlot = -1; _amountPanel.SetActive(false); Refresh(); }

        private void Refresh()
        {
            if (_inventory == null || _inventory.ItemDict == null) return;
            var items = _inventory.ItemDict.OrderBy(pair => pair.Key)
                .Where(pair => _category == Category.All ||
                    (_category == Category.Weapon && (pair.Value.ItemData is WeaponDataSO || pair.Value.ItemData is WeaponItemDataSO)) ||
                    (_category == Category.Armor && pair.Value.ItemData is ArmorDataSO))
                .ToList();
            int count = _category == Category.All ? Mathf.Max(_capacity, items.Count) : items.Count;
            while (_slots.Count < count) CreateSlot();
            for (int i = 0; i < _slots.Count; i++)
            {
                SlotView view = _slots[i];
                view.Object.SetActive(i < count);
                if (i >= count) continue;
                InventoryItem item = i < items.Count ? items[i].Value : null;
                view.SlotIndex = item != null ? items[i].Key : -1;
                view.Icon.sprite = item?.ItemData != null ? item.ItemData.ItemIcon : null;
                view.Icon.enabled = view.Icon.sprite != null;
                view.Amount.text = item != null && item.StackSize > 1 ? item.StackSize.ToString() : string.Empty;
            }
            UpdatePreview();
        }

        private void CreateSlot()
        {
            GameObject obj = Instantiate(_slotTemplate, _content);
            var view = new SlotView { Object = obj, Icon = obj.transform.Find("Icon").GetComponent<Image>(),
                Amount = obj.transform.Find("Amount").GetComponent<TMP_Text>() };
            Button button = obj.GetComponent<Button>();
            if (button == null) button = obj.AddComponent<Button>();
            button.onClick.AddListener(() => { _selectedSlot = view.SlotIndex; _amountPanel.SetActive(false); UpdatePreview(); });
            _slots.Add(view);
        }

        private void UpdatePreview()
        {
            InventoryItem item = _selectedSlot >= 0 ? _inventory.GetItem(_selectedSlot) : null;
            AbstractItemDataSO data = item?.ItemData;
            _previewIcon.sprite = data != null ? data.ItemIcon : null;
            _previewIcon.enabled = _previewIcon.sprite != null;
            _previewName.text = data != null ? (string.IsNullOrEmpty(data.AssetName) ? data.name : data.AssetName) : string.Empty;
            string stats = data switch
            {
                WeaponDataSO weapon => $"공격력 {weapon.BaseDamage:0.##}",
                ArmorDataSO armor => $"방어력 {armor.defense}",
                ConsumableItemDataSO consumable => $"회복량 {consumable.healAmount}",
                ArtifactDataSO artifact => $"쿨타임 {artifact.cooldown:0.##}초",
                _ => string.Empty
            };
            string description = data != null ? data.GetDescription() : string.Empty;
            _previewDescription.text = string.IsNullOrWhiteSpace(stats) ? description ?? string.Empty :
                string.IsNullOrWhiteSpace(description) ? stats : $"{stats}\n\n{description}";
            bool hasItem = data != null;
            _actions.SetActive(hasItem);
            _interactHint.SetActive(false);
            bool weaponItem = data is WeaponDataSO;
            _equipButton.gameObject.SetActive(weaponItem);
            _equipButton.interactable = weaponItem && _weaponHolder != null && !_weaponHolder.IsCombatLocked;
            _equipLabel.text = weaponItem && _weaponHolder != null && _weaponHolder.CurrentWeaponData == data ? "해제하기" : "장착하기";
            _consumeButton.gameObject.SetActive(data is ConsumableItemDataSO);
            _consumeButton.interactable = _health != null && data is ConsumableItemDataSO c && c.healAmount > 0 && _health.CurrentHealth > 0 && _health.CurrentHealth < _health.MaxHealth;
            _removeButton.gameObject.SetActive(hasItem);
            _removeButton.interactable = !weaponItem || _weaponHolder == null || _weaponHolder.CurrentWeaponData != data || item.StackSize > 1;
            if (!hasItem) _amountPanel.SetActive(false);
        }

        private void ToggleWeapon()
        {
            if (_inventory?.GetItem(_selectedSlot)?.ItemData is not WeaponDataSO weapon || _weaponHolder == null) return;
            if (weapon.WeaponType != WeaponType.Hand && weapon.WeaponPrefab == null) { Debug.LogWarning("무기 프리팹이 없습니다.", this); return; }
            bool success = _weaponHolder.CurrentWeaponData == weapon ? _weaponHolder.TryUnequipWeapon() : _weaponHolder.TryChangeWeapon(weapon);
            if (!success) Debug.LogWarning("현재 무기를 변경할 수 없습니다.", this);
            UpdatePreview();
        }

        private void ChooseAmount(bool consuming)
        {
            InventoryItem item = _inventory?.GetItem(_selectedSlot);
            if (item == null) return;
            int max = item.StackSize;
            if (!consuming && item.ItemData is WeaponDataSO weapon && _weaponHolder != null && _weaponHolder.CurrentWeaponData == weapon) max--;
            if (max <= 0) return;
            _consuming = consuming;
            _amountTitle.text = consuming ? "몇 개를 사용할까?" : "몇 개를 버릴까?";
            _amountSlider.minValue = 1;
            _amountSlider.maxValue = max;
            _amountSlider.value = 1;
            UpdateAmountLabel(1);
            _amountPanel.SetActive(true);
        }

        private void UpdateAmountLabel(float value) => _amountLabel.text = Mathf.RoundToInt(value).ToString();

        private void ApplyAmount()
        {
            InventoryItem item = _inventory?.GetItem(_selectedSlot);
            if (item == null) { _amountPanel.SetActive(false); return; }
            int count = Mathf.Clamp(Mathf.RoundToInt(_amountSlider.value), 1, item.StackSize);
            if (_consuming)
            {
                if (item.ItemData is not ConsumableItemDataSO consumable || _health == null || consumable.healAmount <= 0 || _health.CurrentHealth <= 0) return;
                int needed = Mathf.CeilToInt((_health.MaxHealth - _health.CurrentHealth) / consumable.healAmount);
                count = Mathf.Min(count, needed);
                //if (count <= 0 || _health.RestoreHealth((float)consumable.healAmount * count) <= 0) return;
            }
            else if (item.ItemData is WeaponDataSO weapon && _weaponHolder != null && _weaponHolder.CurrentWeaponData == weapon)
                count = Mathf.Min(count, item.StackSize - 1);
            if (count <= 0) return;
            _amountPanel.SetActive(false);
            _inventory.RemoveAt(_selectedSlot, count);
        }
    }
}
