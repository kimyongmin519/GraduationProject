using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace Member.KYM.Scripts.Player
{
    [CreateAssetMenu(fileName = "Player Input", menuName = "KymSO/SO/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        public event Action<Vector2> OnMovementChange;
        public Vector2 Movement {get; private set;}
        public event Action OnAttackKeyPressed;
        public event Action OnSlideKeyPressed;
        public event Action<bool> OnSprintKeyPressed;
        public event Action OnInteractKeyPressed;
        public event Action OnInventoryKeyPressed;
        public event Action OnMenuKeyPressed;
        public event Action<bool> OnInventoryAvailabilityChanged;
        public event Action OnLockOnKeyPressed;
        public bool CanUseInventory => _controls != null && _controls.UI.Inventory.enabled
            && IsInputAllowed(PlayerInputMask.Inventory);
        public bool IsSprintPressed { get; private set; }
        public bool IsSlidePressed => _controls != null && _controls.Player.Slide.IsPressed();
        public bool IsHeavyAttackPressed => _controls != null && _controls.Player.Sprint.IsPressed();
        public PlayerInputMask AllowedInputs { get; private set; } = PlayerInputMask.All;
        
        public delegate void SkillKeyPress(int keyCode, bool isPressed);
        public event SkillKeyPress OnSkillKeyPressed;

        [SerializeField] private LayerMask whatIsGround;
        private Controls _controls;
        private readonly Dictionary<object, PlayerInputMask> _inputRestrictions = new();
        private readonly HashSet<int> _pressedSkillKeys = new();
        private Vector2 _rawMovement;
        private bool _rawSprintPressed;
        private bool _inventoryAvailable;

        private Vector3 _worldMousePosition;
        private Vector2 _screenMousePosition;

        private Camera _mainCam;

        public Camera MainCam
        {
            get
            {
                if(_mainCam == null)
                    _mainCam = Camera.main;
                return _mainCam;
            }
        }

        private void OnEnable()
        {
            _inputRestrictions.Clear();
            AllowedInputs = PlayerInputMask.All;
            _rawMovement = Vector2.zero;
            Movement = Vector2.zero;
            SetSprintPressed(false);
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
                _controls.Player.Sprint.wantsInitialStateCheck = true;
                _controls.UI.Inventory.performed += HandleInventoryInput;
                _controls.UI.Menu.performed += HandleMenuInput;
            }
            _controls.Player.Enable();
            _controls.UI.Inventory.Enable();
            _controls.UI.Menu.Enable();
            PublishInventoryAvailability();
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
            _controls.UI.Inventory.Disable();
            _controls.UI.Menu.Disable();
            SetSprintPressed(false);
            _rawMovement = Vector2.zero;
            PublishMovement();
            ReleaseSkillKeys();
            _inputRestrictions.Clear();
            AllowedInputs = PlayerInputMask.All;
            PublishInventoryAvailability();
        }

        public bool IsInputAllowed(PlayerInputMask input) => (AllowedInputs & input) == input;

        public void SetInputRestriction(object source, PlayerInputMask allowedInputs)
        {
            _inputRestrictions[source] = allowedInputs;
            RefreshInputRestrictions();
        }

        public void ClearInputRestriction(object source)
        {
            if (_inputRestrictions.Remove(source)) RefreshInputRestrictions();
        }

        private void RefreshInputRestrictions()
        {
            AllowedInputs = PlayerInputMask.All;
            foreach (PlayerInputMask restriction in _inputRestrictions.Values)
                AllowedInputs &= restriction;
            PublishMovement();
            PublishSprint();
            if (!IsInputAllowed(PlayerInputMask.Skill)) ReleaseSkillKeys();
            PublishInventoryAvailability();
        }

        private void HandleInventoryInput(InputAction.CallbackContext context)
        {
            if (context.performed && CanUseInventory)
                OnInventoryKeyPressed?.Invoke();
        }

        private void HandleMenuInput(InputAction.CallbackContext context)
        {
            OnMenuKeyPressed?.Invoke();
        }

        public void EnableMenuInput() => _controls.UI.Menu.Enable();

        private void PublishInventoryAvailability()
        {
            bool available = CanUseInventory;
            if (_inventoryAvailable == available) return;
            _inventoryAvailable = available;
            OnInventoryAvailabilityChanged?.Invoke(available);
        }

        private void PublishMovement()
        {
            Vector2 movement = IsInputAllowed(PlayerInputMask.Move) ? _rawMovement : Vector2.zero;
            if (Movement == movement) return;
            Movement = movement;
            OnMovementChange?.Invoke(Movement);
        }

        private void PublishSprint()
        {
            bool pressed = _rawSprintPressed && IsInputAllowed(PlayerInputMask.Sprint);
            if (IsSprintPressed == pressed) return;
            IsSprintPressed = pressed;
            OnSprintKeyPressed?.Invoke(pressed);
        }

        private void ReleaseSkillKeys()
        {
            if (_pressedSkillKeys.Count == 0) return;
            int[] keys = new int[_pressedSkillKeys.Count];
            _pressedSkillKeys.CopyTo(keys);
            _pressedSkillKeys.Clear();
            foreach (int key in keys) OnSkillKeyPressed?.Invoke(key, false);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            _rawMovement = context.ReadValue<Vector2>();
            PublishMovement();
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            // 기존 Shift 바인딩은 강공격 보조키로 읽고, 달리기는 Slide의 Hold에서 처리한다.
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(context.performed && (IsInputAllowed(PlayerInputMask.Attack)
                || IsInputAllowed(PlayerInputMask.HeavyAttack) || IsInputAllowed(PlayerInputMask.RunningAttack)))
                OnAttackKeyPressed?.Invoke();
        }

        public void OnSlide(InputAction.CallbackContext context)
        {
            if (context.performed && context.interaction is TapInteraction)
            {
                SetSprintPressed(false);
                if (IsInputAllowed(PlayerInputMask.Roll)) OnSlideKeyPressed?.Invoke();
            }
            else if (context.performed && context.interaction is HoldInteraction)
            {
                // 홀드 판정과 키 해제가 같은 업데이트에서 처리될 수 있다.
                SetSprintPressed(context.ReadValueAsButton());
            }
            else if (context.canceled)
                SetSprintPressed(false);
        }

        public void SetSprintPressed(bool isPressed)
        {
            _rawSprintPressed = isPressed;
            PublishSprint();
        }

        public void OnSkill(InputAction.CallbackContext context)
        {
            int keyCode = context.action.GetBindingIndexForControl(context.control);
            
            if(context.performed && IsInputAllowed(PlayerInputMask.Skill))
            {
                _pressedSkillKeys.Add(keyCode);
                OnSkillKeyPressed?.Invoke(keyCode, true);
            }
            else if(context.canceled && _pressedSkillKeys.Remove(keyCode))
                OnSkillKeyPressed?.Invoke(keyCode, false);
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if(context.performed && IsInputAllowed(PlayerInputMask.Interact))
                OnInteractKeyPressed?.Invoke();
        }

        public void OnLockOn(InputAction.CallbackContext context)
        {
            if (context.performed && IsInputAllowed(PlayerInputMask.LockOn))
                OnLockOnKeyPressed?.Invoke();
        }

        // 대화는 상호작용을 남기고, 시작 연출은 모든 입력을 막을 수 있다.
        public void SetPlayerControl(bool isOn) => SetPlayerControl(isOn, true);

        public void SetPlayerControl(bool isOn, bool allowInteraction)
        {
            if (isOn)
            {
                _controls.Player.Enable();
                _controls.UI.Inventory.Enable();
            }
            else
            {
                _controls.Player.Disable();
                _controls.UI.Inventory.Disable();
                SetSprintPressed(false);
                if (allowInteraction)
                    _controls.Player.Interact.Enable();
            }
            PublishInventoryAvailability();
        }

        public void OnPointer(InputAction.CallbackContext context)
        {
            _screenMousePosition = context.ReadValue<Vector2>();
        }

        public bool TryGetMousePositionOnPlane(Vector3 playerPosition, out Vector3 position)
        {
            position = playerPosition;
            if (MainCam == null) return false; //교차점을 못 구했다면 걍 플레이어 위치로 하고 false 반환

            Ray ray = MainCam.ScreenPointToRay(_screenMousePosition);
            
            Plane plane = new Plane(Vector3.up, playerPosition);  // 플레이어 위치를 지나고, 위쪽을 법선으로 하는 수평면을 만들기
            if (!plane.Raycast(ray, out float distance)) return false;

            position = ray.GetPoint(distance);
            return true;
        }

        public Vector3 GetWorldMousePosition()
        {
            TryGetWorldMousePosition(out _);
            return _worldMousePosition;
        }

        public bool TryGetWorldMousePosition(out Vector3 position)
        {
            position = _worldMousePosition;
            if (MainCam == null) return false;
            Ray ray = MainCam.ScreenPointToRay(_screenMousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, MainCam.farClipPlane,
                    whatIsGround, QueryTriggerInteraction.Ignore)) return false;
            position = _worldMousePosition = hit.point;
            return true;
        }
    }
}
