using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KDH._03.Scripts.NpcTalk;
using Member.KDH._03.Scripts.Shop;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Member.CHJ.Scripts.UI
{
    // UI들을 키고 닫고 하는 관리자. Order까지 관리함.
    [DefaultExecutionOrder(-1000)]
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private PlayerInputSO playerInput;
        [SerializeField, Tooltip("원소 교체를 여닫는 키")] private InputAction elementKey = new("Element", binding: "<Keyboard>/g");
        [SerializeField, Tooltip("창의 확인 버튼 대신 누르는 키")] private InputAction confirmKey = new("Confirm", binding: "<Keyboard>/f");

        private readonly Dictionary<UIType, AbstractUI> _uis = new();
        // 현재 켜진 창. IWindowUI가 아니면 넣지 않음. 아닌 경우 -> 자막, 연출용 HUD
        private AbstractUI _currentWindow;
        // 연출이 끝나면 열 것
        private readonly HashSet<AbstractUI> _waiting = new();
        private bool _isTimelinePlaying;

        private void Awake()
        {
            uiChannel.AddListener<UIRegisterEvent>(HandleRegister);
            uiChannel.AddListener<UIUnregisterEvent>(HandleUnregister);
            uiChannel.AddListener<UIOpenEvent>(HandleOpen);
            uiChannel.AddListener<UICloseEvent>(HandleClose);
            uiChannel.AddListener<TimelineStartedEvent>(HandleTimelineStarted);
            uiChannel.AddListener<TimelineEndedEvent>(HandleTimelineEnded);
            playerInput.OnMenuKeyPressed += HandleMenuKey;
            playerInput.OnInventoryKeyPressed += HandleInventoryKey;
            elementKey.performed += HandleElementKey;
            elementKey.Enable();
            confirmKey.performed += HandleConfirmKey;
            confirmKey.Enable();
        }

        private void OnDestroy()
        {
            uiChannel.RemoveListener<UIRegisterEvent>(HandleRegister);
            uiChannel.RemoveListener<UIUnregisterEvent>(HandleUnregister);
            uiChannel.RemoveListener<UIOpenEvent>(HandleOpen);
            uiChannel.RemoveListener<UICloseEvent>(HandleClose);
            uiChannel.RemoveListener<TimelineStartedEvent>(HandleTimelineStarted);
            uiChannel.RemoveListener<TimelineEndedEvent>(HandleTimelineEnded);
            playerInput.OnMenuKeyPressed -= HandleMenuKey;
            playerInput.OnInventoryKeyPressed -= HandleInventoryKey;
            elementKey.performed -= HandleElementKey;
            elementKey.Disable();
            confirmKey.performed -= HandleConfirmKey;
            confirmKey.Disable();
            // SO라서 풀지 않으면 다음 씬까지 조작이 막힘
            foreach (AbstractUI ui in _uis.Values) playerInput.ClearInputRestriction(ui);
        }

        public bool IsOpen(UIType type) => _uis.TryGetValue(type, out AbstractUI ui) && ui.IsOpen;
        
        //type에 맞는 UI를 켜주고 UI의 입력을 활성화 해줌. ui가 인벤
        public void Open(UIType type)
        {
            AbstractUI ui = Find(type);
            if (ui == null || ui.IsOpen) return;
            if (_isTimelinePlaying && ui.HideInTimeline)
            {
                _waiting.Add(ui);
                return;
            }

            // 창을 바꿀 때 조작이 잠깐 풀리지 않게 먼저 막음
            playerInput.SetInputRestriction(ui, ui.AllowedInputs);
            if (ui is IWindowUI)
            {
                if (_currentWindow != null) Close(_currentWindow.Type);
                _currentWindow = ui;
            }
            ui.Show();
        }

        public void Close(UIType type)
        {
            AbstractUI ui = Find(type);
            if (ui == null) return;
            _waiting.Remove(ui);
            if (!ui.IsOpen) return;

            if (_currentWindow == ui) _currentWindow = null;
            playerInput.ClearInputRestriction(ui);
            ui.Hide();
        }

        public void Toggle(UIType type)
        {
            if (IsOpen(type)) Close(type);
            else Open(type);
        }

        private void HandleRegister(UIRegisterEvent evt)
        {
            // 돌려쓰는 객체라 초기화 도중 값이 바뀔 수 있어서 먼저 꺼내둠
            AbstractUI ui = evt.UI;
            if (_uis.TryAdd(ui.Type, ui))
            {
                ui.Initialize();
                ui.SetOrder((int)ui.Type);
            }
            else Debug.LogError($"{ui.Type} UI가 두 개 이상 있습니다.", ui);
        }

        private void HandleUnregister(UIUnregisterEvent evt)
        {
            AbstractUI ui = evt.UI;
            _uis.Remove(ui.Type);
            _waiting.Remove(ui);
            if (_currentWindow == ui) _currentWindow = null;
            playerInput.ClearInputRestriction(ui);
        }

        private void HandleOpen(UIOpenEvent evt) => Open(evt.Type);
        private void HandleClose(UICloseEvent evt) => Close(evt.Type);

        // 연출 중에는 창을 닫고 HUD 같은 것을 숨긴다.
        private void HandleTimelineStarted(TimelineStartedEvent evt)
        {
            _isTimelinePlaying = true;
            if (_currentWindow != null) Close(_currentWindow.Type);
            foreach (AbstractUI ui in _uis.Values)
            {
                if (!ui.HideInTimeline || !ui.IsOpen) continue;
                Close(ui.Type);
                _waiting.Add(ui);
            }
        }

        private void HandleTimelineEnded(TimelineEndedEvent evt)
        {
            _isTimelinePlaying = false;
            if (!gameObject.scene.isLoaded) return; // 씬이 사라지는 중
            foreach (AbstractUI ui in _waiting) Open(ui.Type);
            _waiting.Clear();
        }

        // ESC: 열린 창을 닫고, 없으면 설정을 엶
        private void HandleMenuKey()
        {
            if (ShopUI.IsOpen) return; // 상점은 ESC를 직접 읽어서 닫힘
            if (TalkManager.IsTalking) return; // 대화 중에는 설정을 열지 않음

            if (_currentWindow != null) Close(_currentWindow.Type);
            else if (_uis.ContainsKey(UIType.Settings)) Open(UIType.Settings);
        }

        // Tab
        private void HandleInventoryKey()
        {
            if (_uis.ContainsKey(UIType.Inventory)) Toggle(UIType.Inventory);
        }

        // G: 다른 창이 없을 때만 연다. 대화, 상점, 연출에서는 인벤토리처럼 열리지 않는다.
        private void HandleElementKey(InputAction.CallbackContext context)
        {
            if (!_uis.ContainsKey(UIType.ElementSwapper)) return;

            if (IsOpen(UIType.ElementSwapper)) Close(UIType.ElementSwapper);
            else if (_currentWindow == null && playerInput.CanUseInventory) Open(UIType.ElementSwapper);
        }

        // F
        private void HandleConfirmKey(InputAction.CallbackContext context)
        {
            if (_currentWindow is IConfirmWindow window) window.Confirm();
        }

        private AbstractUI Find(UIType type)
        {
            if (_uis.TryGetValue(type, out AbstractUI ui)) return ui;
            Debug.LogWarning($"{type} UI가 없습니다.", this);
            return null;
        }
    }
}
