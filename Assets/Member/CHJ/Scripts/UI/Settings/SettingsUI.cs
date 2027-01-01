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
            View.Master.Changed += settings.SetMasterVolume;
            View.Sfx.Changed += settings.SetSfxVolume;
            View.Bgm.Changed += settings.SetBgmVolume;
            View.Resolution.onValueChanged.AddListener(settings.SetResolution);
            View.CloseButton.onClick.AddListener(RequestClose);
        }

        protected override void OnOpen()
        {
            View.Master.SetValue(settings.MasterVolume);
            View.Sfx.SetValue(settings.SfxVolume);
            View.Bgm.SetValue(settings.BgmVolume);
            View.SetResolutions(settings.Resolutions.Select(size => $"{size.x} × {size.y}"), settings.ResolutionIndex);
            View.SelectFirst();
        }
    }
}
