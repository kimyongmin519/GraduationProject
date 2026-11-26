using System.Collections.Generic;
using System.Linq;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat;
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
            main.Find("Consume").gameObject.SetActive(false);
            main.Find("Interact").gameObject.SetActive(false);
            main.Find("Preview/InteractPanel").gameObject.SetActive(false);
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
        }

        private void Open()
        {
            _player = FindFirstObjectByType<PlayerController>();
            PlayerInventoryModule inventory = _player != null ? _player.GetModule<PlayerInventoryModule>() : null;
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

        private void ShowAll() { _category = Category.All; _selectedSlot = -1; Refresh(); }
        private void ShowWeapons() { _category = Category.Weapon; _selectedSlot = -1; Refresh(); }
        private void ShowArmor() { _category = Category.Armor; _selectedSlot = -1; Refresh(); }

        private void Refresh()
        {
            if (_inventory == null || _inventory.ItemDict == null) return;
            var items = _inventory.ItemDict.OrderBy(pair => pair.Key)
                .Where(pair => _category == Category.All ||
                    (_category == Category.Weapon && pair.Value.ItemData is WeaponItemDataSO))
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
            button.onClick.AddListener(() => { _selectedSlot = view.SlotIndex; UpdatePreview(); });
            _slots.Add(view);
        }

        private void UpdatePreview()
        {
            InventoryItem item = _selectedSlot >= 0 ? _inventory.GetItem(_selectedSlot) : null;
            AbstractItemDataSO data = item?.ItemData;
            _previewIcon.sprite = data != null ? data.ItemIcon : null;
            _previewIcon.enabled = _previewIcon.sprite != null;
            _previewName.text = data != null ? (string.IsNullOrEmpty(data.AssetName) ? data.name : data.AssetName) : string.Empty;
            _previewDescription.text = data != null ? data.GetDescription() : string.Empty;
        }
    }
}
