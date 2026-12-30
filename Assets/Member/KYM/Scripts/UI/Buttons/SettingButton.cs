using Member.PJM.Scripts.UI;
using UnityEngine;

namespace Member.KYM.Scripts.UI.Buttons
{
    public class SettingButton : MonoBehaviour
    {
        public void ShowSettingUI()
        {
            CanvasFadeEvents.Show(CanvasType.Settings);
        }

        public void HideSettingUI()
        {
            CanvasFadeEvents.Hide(CanvasType.Settings);
        }
    }
}