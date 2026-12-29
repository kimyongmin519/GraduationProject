using System.Linq;
using Member.KYM.Scripts.UI;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 설정 값(Model)과 설정 화면(View)을 잇는다.
    public class SettingsUI : AbstractUI<SettingsView>, IWindowUI
    {
        [SerializeField] private GameSettingsController settings;

        protected override void OnInitialize()
        {
            View.Master.onValueChanged.AddListener(settings.SetMasterVolume);
            View.Sfx.onValueChanged.AddListener(settings.SetSfxVolume);
            View.Bgm.onValueChanged.AddListener(settings.SetBgmVolume);
            View.Resolution.onValueChanged.AddListener(settings.SetResolution);
            View.CloseButton.onClick.AddListener(RequestClose);
        }

        protected override void OnOpen()
        {
            View.Master.SetValueWithoutNotify(settings.MasterVolume);
            View.Sfx.SetValueWithoutNotify(settings.SfxVolume);
            View.Bgm.SetValueWithoutNotify(settings.BgmVolume);
            View.SetResolutions(settings.Resolutions.Select(size => $"{size.x} × {size.y}"), settings.ResolutionIndex);
        }
    }
}
