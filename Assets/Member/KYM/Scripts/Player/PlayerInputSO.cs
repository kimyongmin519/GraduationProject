using System;
using UnityEngine;
using UnityEngine.InputSystem;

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
        public bool IsSprintPressed { get; private set; }
        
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
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }
            _controls.Player.Enable();
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            Movement = context.ReadValue<Vector2>();
            OnMovementChange?.Invoke(Movement);
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                IsSprintPressed = true;
                OnSprintKeyPressed?.Invoke(true);
            }
            else if (context.canceled)
            {
                IsSprintPressed = false;
                OnSprintKeyPressed?.Invoke(false);
            }
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnAttackKeyPressed?.Invoke();
        }

        public void OnSlide(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnSlideKeyPressed?.Invoke();
        }

        public void OnSkill(InputAction.CallbackContext context)
        {
            int keyCode = context.action.GetBindingIndexForControl(context.control);
            
            if(context.performed)
                OnSkillKeyPressed?.Invoke(keyCode, true);
            else if(context.canceled)
                OnSkillKeyPressed?.Invoke(keyCode, false);
        }

        public void OnPointer(InputAction.CallbackContext context)
        {
            _screenMousePosition = context.ReadValue<Vector2>();
        }

        public Vector3 GetWorldMousePosition()
        {
            if(MainCam == null)
                return _worldMousePosition;
            
            Ray camRay = MainCam.ScreenPointToRay(_screenMousePosition);
            if (Physics.Raycast(camRay, out RaycastHit hit, MainCam.farClipPlane, whatIsGround))
            {
                _worldMousePosition = hit.point;
            }
            return _worldMousePosition;
        }
    }
}
