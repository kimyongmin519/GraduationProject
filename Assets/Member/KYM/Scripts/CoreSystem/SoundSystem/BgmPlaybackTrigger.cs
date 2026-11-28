using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.SoundSystem
{
    public class BgmPlaybackTrigger : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO music;
        [SerializeField, Min(0f)] private float fadeDuration = 2f;
        [SerializeField] private bool playOnStart;

        private void Start()
        {
            if (playOnStart && music != null) PlayMusic();
        }

        public void PlayMusic() => soundChannel.RaiseEvent(BgmEvents.Play.InitData(music, fadeDuration));
        public void StopMusic() => soundChannel.RaiseEvent(BgmEvents.Stop.InitData(fadeDuration));
    }
}
