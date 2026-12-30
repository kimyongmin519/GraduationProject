using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Member.KYM.Scripts.UI
{
    public class GameSettingsController : MonoBehaviour
    {
        private const string MasterKey = "Settings.MasterVolume";
        private const string SfxKey = "Settings.SfxVolume";
        private const string BgmKey = "Settings.BgmVolume";
        private const string WidthKey = "Settings.ResolutionWidth";
        private const string HeightKey = "Settings.ResolutionHeight";

        [SerializeField] private AudioMixer audioMixer;
        private readonly List<Vector2Int> _resolutions = new();

        public float MasterVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public float BgmVolume { get; private set; }
        public IReadOnlyList<Vector2Int> Resolutions => _resolutions;
        public int ResolutionIndex { get; private set; }

        private void Awake()
        {
            MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, 1f));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));
            BgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(BgmKey, 1f));

            foreach (Resolution resolution in Screen.resolutions)
            {
                Vector2Int size = new(resolution.width, resolution.height);
                if (!_resolutions.Contains(size)) _resolutions.Add(size);
            }

            Vector2Int current = new(Screen.width, Screen.height);
            if (!_resolutions.Contains(current)) _resolutions.Add(current);
            Vector2Int saved = new(PlayerPrefs.GetInt(WidthKey, current.x),
                PlayerPrefs.GetInt(HeightKey, current.y));
            ResolutionIndex = _resolutions.IndexOf(saved);
            if (ResolutionIndex < 0) ResolutionIndex = _resolutions.IndexOf(current);
        }

        private void Start()
        {
            ApplyVolume("MasterVolume", MasterVolume);
            ApplyVolume("SfxVolume", SfxVolume);
            ApplyVolume("BgmVolume", BgmVolume);
            if (PlayerPrefs.HasKey(WidthKey)) ApplyResolution(ResolutionIndex);
        }

        public void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            SaveVolume(MasterKey, "MasterVolume", MasterVolume);
        }

        public void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            SaveVolume(SfxKey, "SfxVolume", SfxVolume);
        }

        public void SetBgmVolume(float value)
        {
            BgmVolume = Mathf.Clamp01(value);
            SaveVolume(BgmKey, "BgmVolume", BgmVolume);
        }

        private void SaveVolume(string key, string parameter, float value)
        {
            ApplyVolume(parameter, value);
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        private void ApplyVolume(string parameter, float value)
        {
            float decibels = value <= 0f ? -80f : Mathf.Max(-80f, Mathf.Log10(value) * 20f);
            audioMixer.SetFloat(parameter, decibels);
        }

        public void SetResolution(int index)
        {
            ResolutionIndex = index;
            ApplyResolution(index);
            Vector2Int size = _resolutions[index];
            PlayerPrefs.SetInt(WidthKey, size.x);
            PlayerPrefs.SetInt(HeightKey, size.y);
            PlayerPrefs.Save();
        }

        private void ApplyResolution(int index)
        {
            Vector2Int size = _resolutions[index];
            Screen.SetResolution(size.x, size.y, Screen.fullScreenMode);
        }
    }
}
