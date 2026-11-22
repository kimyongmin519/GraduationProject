using System;
using UnityEngine;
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
        public bool IsSprintPressed { get; private set; }
        public bool IsHeavyAttackPressed => _controls.Player.Sprint.IsPressed();
        
        public delegate void SkillKeyPress(int keyCode, bool isPressed);
        public event SkillKeyPress OnSkillKeyPressed;

        [SerializeField] private LayerMask whatIsGround;
        private Controls _controls;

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
            SetSprintPressed(false);
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
                _controls.Player.Sprint.wantsInitialStateCheck = true;
            }
            _controls.Player.Enable();
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
            SetSprintPressed(false);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            Movement = context.ReadValue<Vector2>();
            OnMovementChange?.Invoke(Movement);
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            // 기존 Shift 바인딩은 강공격 보조키로 읽고, 달리기는 Slide의 Hold에서 처리한다.
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnAttackKeyPressed?.Invoke();
        }

        public void OnSlide(InputAction.CallbackContext context)
        {
            if (context.performed && context.interaction is TapInteraction)
            {
                SetSprintPressed(false);
                OnSlideKeyPressed?.Invoke();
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
            if (IsSprintPressed == isPressed) return;
            IsSprintPressed = isPressed;
            OnSprintKeyPressed?.Invoke(isPressed);
        }

        public void OnSkill(InputAction.CallbackContext context)
        {
            int keyCode = context.action.GetBindingIndexForControl(context.control);
            
            if(context.performed)
                OnSkillKeyPressed?.Invoke(keyCode, true);
            else if(context.canceled)
                OnSkillKeyPressed?.Invoke(keyCode, false);
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnInteractKeyPressed?.Invoke();
        }

        // 대화는 상호작용을 남기고, 시작 연출은 모든 입력을 막을 수 있다.
        public void SetPlayerControl(bool isOn) => SetPlayerControl(isOn, true);

        public void SetPlayerControl(bool isOn, bool allowInteraction)
        {
            if (isOn)
            {
                _controls.Player.Enable();
            }
            else
            {
                _controls.Player.Disable();
                SetSprintPressed(false);
                if (allowInteraction)
                    _controls.Player.Interact.Enable();
            }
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
