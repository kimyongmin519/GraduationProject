using Member.PJM.Scripts.UI;
using UnityEngine;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.UI.Buttons
{
    public class ShowSetting : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO playerInput;

        private void OnEnable()
        {
            if (playerInput != null)
            {
                playerInput.EnableMenuInput();
                playerInput.OnMenuKeyPressed += SendSettingUI;
            }
        }

        private void OnDisable()
        {
            if (playerInput != null)
                playerInput.OnMenuKeyPressed -= SendSettingUI;
        }

        public void SendSettingUI()
        {
            CanvasFadeEvents.Toggle(CanvasType.Settings);
        }
    }
}
