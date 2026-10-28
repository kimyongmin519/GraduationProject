using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Member.KDH._03.Scripts.UI
{
    public class InventoryToggle : MonoBehaviour
    {
        public GameObject inventoryPanel;

        private PlayerInputSO playerInput;

        private void Start()
        {
            playerInput = FindFirstObjectByType<PlayerController>().PlayerInput;
            inventoryPanel.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                bool isOpen = !inventoryPanel.activeSelf;
                inventoryPanel.SetActive(isOpen);
                playerInput.SetPlayerControl(!isOpen, false);
            }
        }
    }
}
