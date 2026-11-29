using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;
using UnityEngine.Audio;

namespace Member.KYM.Scripts.CoreSystem.SoundSystem
{
    public class BgmManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField, Min(0f)] private float timelineReturnFadeDuration = 2f;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioSource firstSource;
        [SerializeField] private AudioSource secondSource;

        private static BgmManager _instance;
        private AudioSource[] _sources;
        private readonly float[] _levels = new float[2];
        private readonly float[] _fadeStarts = new float[2];
        private readonly List<AudioEffectEnvelope> _ducks = new();
        private int _currentIndex = -1;
        private int _targetIndex = -1;
        private float _targetVolume;
        private float _fadeDuration;
        private float _fadeElapsed;
        private bool _transitioning;
        private bool _hasPendingPlay;
        private SoundClipSO _pendingMusic;
        private float _pendingFade;
        private bool _pendingRestart;
        private bool _timelinePlaying;
        private SoundClipSO _timelineReturnMusic;

        public SoundClipSO CurrentMusic { get; private set; }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            _sources = new[] { firstSource, secondSource };
            foreach (AudioSource source in _sources)
            {
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.dopplerLevel = 0f;
                source.outputAudioMixerGroup = musicGroup;
                source.volume = 0f;
            }
            if (Application.isPlaying)
            {
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnEnable()
        {
            if (_instance != this) return;
            soundChannel.AddListener<PlayBgmEvent>(HandlePlay);
            soundChannel.AddListener<StopBgmEvent>(HandleStop);
            soundChannel.AddListener<DuckBgmEvent>(HandleDuck);
            if (uiChannel != null)
            {
                uiChannel.AddListener<TimelineStartedEvent>(HandleTimelineStarted);
                uiChannel.AddListener<TimelineEndedEvent>(HandleTimelineEnded);
            }
        }

        private void HandlePlay(PlayBgmEvent evt)
        {
            SoundClipSO music = evt.Music?.GetPlaybackData();
            if (music == null || music.audioClip == null) return;
            if (_timelinePlaying)
            {
                _timelineReturnMusic = music;
                return;
            }
            _hasPendingPlay = false;
            if (!evt.Restart && CurrentMusic == music) return;
            if (_transitioning)
            {
                // 전환 중인 두 곡을 끊지 않고 마지막 요청을 이어서 처리한다.
                _pendingMusic = music;
                _pendingFade = evt.FadeDuration;
                _pendingRestart = evt.Restart;
                _hasPendingPlay = true;
                return;
            }
            BeginPlay(music, evt.FadeDuration);
        }

        private void BeginPlay(SoundClipSO music, float duration)
        {
            _targetIndex = _currentIndex < 0 ? 0 : 1 - _currentIndex;
            AudioSource source = _sources[_targetIndex];
            source.Stop();
            source.clip = music.audioClip;
            source.loop = music.loop;
            source.pitch = Mathf.Clamp(music.pitch, 0.01f, 3f);
            source.volume = 0f;
            _levels[_targetIndex] = 0f;
            _targetVolume = Mathf.Clamp01(music.volume);
            CurrentMusic = music;
            source.Play();
            BeginFade(duration);
        }

        private void HandleStop(StopBgmEvent evt)
        {
            _timelineReturnMusic = null;
            StopMusic(evt.FadeDuration);
        }

        private void StopMusic(float fadeDuration)
        {
            _hasPendingPlay = false;
            _targetIndex = -1;
            CurrentMusic = null;
            BeginFade(fadeDuration);
        }

        private void HandleTimelineStarted(TimelineStartedEvent evt)
        {
            if (!evt.StopBgm || _timelinePlaying) return;

            _timelinePlaying = true;
            _timelineReturnMusic = _hasPendingPlay ? _pendingMusic : CurrentMusic;
            StopMusic(0f);
        }

        private void HandleTimelineEnded(TimelineEndedEvent evt)
        {
            if (!_timelinePlaying) return;

            _timelinePlaying = false;
            if (_timelineReturnMusic == null) return;

            // 종료 콜백에서 새 곡을 요청하면 이전 곡의 복귀 예약을 덮어쓴다.
            _pendingMusic = _timelineReturnMusic;
            _pendingFade = timelineReturnFadeDuration;
            _pendingRestart = true;
            _hasPendingPlay = true;
            _timelineReturnMusic = null;
        }

        private void BeginFade(float duration)
        {
            for (int i = 0; i < _levels.Length; i++) _fadeStarts[i] = _levels[i];
            _fadeElapsed = 0f;
            _fadeDuration = Mathf.Max(0f, duration);
            _transitioning = true;
            if (_fadeDuration == 0f) Tick(0f);
        }

        private void HandleDuck(DuckBgmEvent evt)
        {
            _ducks.Add(new AudioEffectEnvelope(1f - evt.VolumeMultiplier, evt.FadeIn, evt.Duration, evt.FadeOut));
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        private void Tick(float deltaTime)
        {
            float duck = 0f;
            for (int i = _ducks.Count - 1; i >= 0; i--)
            {
                AudioEffectEnvelope effect = _ducks[i];
                effect.Tick(deltaTime);
                if (effect.IsComplete) _ducks.RemoveAt(i);
                else duck = Mathf.Max(duck, effect.Value);
            }
            if (_transitioning)
            {
                _fadeElapsed += deltaTime;
                float progress = _fadeDuration <= 0f ? 1f : Mathf.Clamp01(_fadeElapsed / _fadeDuration);
                float eased = Mathf.SmoothStep(0f, 1f, progress);
                for (int i = 0; i < _levels.Length; i++)
                    _levels[i] = Mathf.Lerp(_fadeStarts[i], i == _targetIndex ? _targetVolume : 0f, eased);
                if (progress >= 1f)
                {
                    _transitioning = false;
                    _currentIndex = _targetIndex;
                    for (int i = 0; i < _sources.Length; i++)
                    {
                        if (i == _currentIndex) continue;
                        _sources[i].Stop();
                        _sources[i].clip = null;
                    }
                }
            }
            for (int i = 0; i < _sources.Length; i++) _sources[i].volume = _levels[i] * (1f - duck);

            if (!_transitioning && _hasPendingPlay)
            {
                SoundClipSO music = _pendingMusic;
                float duration = _pendingFade;
                bool restart = _pendingRestart;
                _hasPendingPlay = false;
                if (restart || CurrentMusic != music) BeginPlay(music, duration);
            }
        }

        private void OnDisable()
        {
            if (_instance != this) return;
            soundChannel.RemoveListener<PlayBgmEvent>(HandlePlay);
            soundChannel.RemoveListener<StopBgmEvent>(HandleStop);
            soundChannel.RemoveListener<DuckBgmEvent>(HandleDuck);
            if (uiChannel != null)
            {
                uiChannel.RemoveListener<TimelineStartedEvent>(HandleTimelineStarted);
                uiChannel.RemoveListener<TimelineEndedEvent>(HandleTimelineEnded);
            }
            foreach (AudioSource source in _sources) source.Stop();
            System.Array.Clear(_levels, 0, _levels.Length);
            _ducks.Clear();
            _transitioning = false;
            _hasPendingPlay = false;
            _timelinePlaying = false;
            _timelineReturnMusic = null;
            _currentIndex = _targetIndex = -1;
            CurrentMusic = null;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}
