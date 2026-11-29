using GGMLib.EventSystem;
using UnityEngine;

namespace GGMLib.SoundSystem
{
    public class SoundEvent
    {
        public static readonly PlaySoundEvent PlaySoundEvent = new PlaySoundEvent();
        public static readonly StopSoundEvent StopSoundEvent = new StopSoundEvent();
        public static readonly MuffleSoundEvent Muffle = new();
        public static readonly ClearSoundMuffleEvent ClearMuffle = new();
        public static readonly SetSoundSlowEvent SetSlow = new();
    }

    public class PlaySoundEvent : GameEvent
    {
        public Vector3 Position;
        public SoundClipSO ClipData;
        public int ChannelNumber;
        public Transform FollowTarget;

        public PlaySoundEvent InitData(Vector3 position, SoundClipSO clipData, int channelNumber = 0, Transform followTarget = null)
        {
            Position = position;
            ClipData = clipData;
            ChannelNumber = channelNumber;
            FollowTarget = followTarget;
            return this;
        }
    }

    public class StopSoundEvent : GameEvent
    {
        public int ChannelNumber;

        public StopSoundEvent Init(int channelNumber = 0)
        {
            ChannelNumber = channelNumber;
            return this;
        }
    }

    public sealed class MuffleSoundEvent : GameEvent
    {
        public float Strength;
        public float FadeIn;
        public float Duration;
        public float FadeOut;

        public MuffleSoundEvent InitData(float strength, float duration, float fadeIn = 0.1f, float fadeOut = 0.3f)
        {
            Strength = strength;
            Duration = duration;
            FadeIn = fadeIn;
            FadeOut = fadeOut;
            return this;
        }
    }

    public sealed class ClearSoundMuffleEvent : GameEvent { }

    public sealed class SetSoundSlowEvent : GameEvent
    {
        public float TimeScale;

        public SetSoundSlowEvent InitData(float timeScale)
        {
            TimeScale = timeScale;
            return this;
        }
    }
}
