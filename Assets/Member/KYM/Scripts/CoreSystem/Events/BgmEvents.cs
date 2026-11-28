using GGMLib.EventSystem;
using GGMLib.SoundSystem;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class BgmEvents
    {
        public static readonly PlayBgmEvent Play = new();
        public static readonly StopBgmEvent Stop = new();
        public static readonly DuckBgmEvent Duck = new();
    }

    public sealed class PlayBgmEvent : GameEvent
    {
        public SoundClipSO Music;
        public float FadeDuration;
        public bool Restart;
        public PlayBgmEvent InitData(SoundClipSO music, float fadeDuration = 2f, bool restart = false)
        {
            Music = music;
            FadeDuration = fadeDuration;
            Restart = restart;
            return this;
        }
    }

    public sealed class StopBgmEvent : GameEvent
    {
        public float FadeDuration;
        public StopBgmEvent InitData(float fadeDuration = 2f)
        {
            FadeDuration = fadeDuration;
            return this;
        }
    }

    public sealed class DuckBgmEvent : GameEvent
    {
        public float VolumeMultiplier;
        public float FadeIn;
        public float Duration;
        public float FadeOut;
        public DuckBgmEvent InitData(float volumeMultiplier, float duration, float fadeIn = 0.15f, float fadeOut = 0.6f)
        {
            VolumeMultiplier = volumeMultiplier;
            Duration = duration;
            FadeIn = fadeIn;
            FadeOut = fadeOut;
            return this;
        }
    }

}
