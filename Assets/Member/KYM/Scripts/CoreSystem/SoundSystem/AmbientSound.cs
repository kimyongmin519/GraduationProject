using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.SoundSystem
{
    public class AmbientSound : MonoBehaviour
    {
        private enum PlaybackMode { Loop, Intermittent }

        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO sound;
        [SerializeField] private PlaybackMode playbackMode;
        [Tooltip("간헐 재생을 시도하는 최소·최대 간격(초)")]
        [SerializeField] private Vector2 interval = new(5f, 10f);
        [SerializeField, Range(0f, 1f)] private float playChance = 1f;

        private const int FirstChannelNumber = 1000000;
        private static int _nextChannelNumber = FirstChannelNumber;
        private int _channelNumber;
        private float _timer;
        private bool _started;
        private bool _loopPlaying;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            _nextChannelNumber = FirstChannelNumber;
        }

        private void Start()
        {
            _channelNumber = _nextChannelNumber++;
            _started = true;
            BeginPlayback();
        }

        private void OnEnable()
        {
            if (_started) BeginPlayback();
        }

        private void BeginPlayback()
        {
            ResetTimer();
            if (soundChannel == null || sound == null) return;

            if (playbackMode == PlaybackMode.Intermittent)
            {
                if (sound.IsLooping)
                    Debug.LogWarning("간헐 환경음에는 Loop가 꺼진 사운드를 연결해 주세요.", this);
                return;
            }

            SoundClipSO playback = sound.GetPlaybackData();
            if (playback == null || !playback.HasClip) return;
            if (!playback.loop)
            {
                Debug.LogWarning("반복 환경음에는 Loop가 켜진 사운드를 연결해 주세요.", this);
                return;
            }

            _loopPlaying = true;
            soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(transform.position, playback, _channelNumber, transform));
        }

        private void Update()
        {
            if (!_started || playbackMode != PlaybackMode.Intermittent) return;
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;

            ResetTimer();
            if (soundChannel == null || sound == null || !sound.HasClip || sound.IsLooping) return;
            if (Random.value >= playChance) return;
            soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(transform.position, sound, followTarget: transform));
        }

        private void ResetTimer()
        {
            float minimum = Mathf.Max(0.1f, interval.x);
            _timer = Random.Range(minimum, Mathf.Max(minimum, interval.y));
        }

        private void OnDisable()
        {
            if (!_loopPlaying) return;
            _loopPlaying = false;
            soundChannel.RaiseEvent(SoundEvent.StopSoundEvent.Init(_channelNumber));
        }
    }
}
