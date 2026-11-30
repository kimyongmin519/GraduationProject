using System.Collections.Generic;
using Member.PJM.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KYM.Scripts.UI
{
    public class SettingsUIController : MonoBehaviour
    {
        [SerializeField] private GameSettingsController settings;
        [SerializeField] private Slider masterVolume;
        [SerializeField] private Slider sfxVolume;
        [SerializeField] private Slider bgmVolume;
        [SerializeField] private TMP_Dropdown resolution;

        private void Start() => RefreshView();

        private void OnEnable()
        {
            masterVolume.onValueChanged.AddListener(settings.SetMasterVolume);
            sfxVolume.onValueChanged.AddListener(settings.SetSfxVolume);
            bgmVolume.onValueChanged.AddListener(settings.SetBgmVolume);
            resolution.onValueChanged.AddListener(settings.SetResolution);
        }

        private void OnDisable()
        {
            masterVolume.onValueChanged.RemoveListener(settings.SetMasterVolume);
            sfxVolume.onValueChanged.RemoveListener(settings.SetSfxVolume);
            bgmVolume.onValueChanged.RemoveListener(settings.SetBgmVolume);
            resolution.onValueChanged.RemoveListener(settings.SetResolution);
        }

        public void RefreshView()
        {
            masterVolume.SetValueWithoutNotify(settings.MasterVolume);
            sfxVolume.SetValueWithoutNotify(settings.SfxVolume);
            bgmVolume.SetValueWithoutNotify(settings.BgmVolume);

            List<string> options = new();
            foreach (Vector2Int size in settings.Resolutions)
                options.Add($"{size.x} × {size.y}");
            resolution.ClearOptions();
            resolution.AddOptions(options);
            resolution.SetValueWithoutNotify(settings.ResolutionIndex);
            resolution.RefreshShownValue();
        }

        public void HideSettings() => CanvasFadeEvents.Hide(CanvasType.Settings);
    }
}
