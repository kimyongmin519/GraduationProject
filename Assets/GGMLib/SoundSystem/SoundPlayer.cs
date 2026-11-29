using System;
using System.Threading;
using System.Threading.Tasks;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Audio;
using IPoolable = GGMLib.ObjectPool.Runtime.IPoolable;
using Random = UnityEngine.Random;

namespace GGMLib.SoundSystem
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : MonoBehaviour, IPoolable
    {
        [field:SerializeField] public PoolItemSO PoolItem { get; set; }
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup musicGroup;
        
        private AudioSource _audioSource;
        private CancellationTokenSource _playbackCancellation;
        private bool _isPlaying;
        private Transform _followTarget;
        private Vector3 _followOffset;
        public GameObject GameObject => this == null ? null : gameObject;

        public event Action<SoundPlayer> OnSoundFinished;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        public void PlaySound(SoundClipSO clipData, Transform followTarget = null)
        {
            StopPlayback();
            clipData = clipData?.GetPlaybackData();
            if (clipData == null || clipData.audioClip == null) return;
            if (clipData.followSource && followTarget != null)
            {
                _followTarget = followTarget;
                _followOffset = transform.position - followTarget.position;
            }
            if (clipData.audioTypes == AudioTypes.Sfx)
            {
                _audioSource.outputAudioMixerGroup = sfxGroup; 
            }
            else if  (clipData.audioTypes == AudioTypes.Music)
            {
                _audioSource.outputAudioMixerGroup = musicGroup;
            }
            
            _audioSource.volume = clipData.volume;
            _audioSource.spatialBlend = clipData.audioTypes == AudioTypes.Sfx && clipData.is3D ? 1f : 0f;
            _audioSource.minDistance = Mathf.Max(0.01f, clipData.minDistance);
            _audioSource.maxDistance = Mathf.Max(_audioSource.minDistance, clipData.maxDistance);
            _audioSource.rolloffMode = AudioRolloffMode.Linear;
            _audioSource.dopplerLevel = 0f;
            _audioSource.pitch = clipData.pitch;

            if (clipData.randomizePitch)
            {
                _audioSource.pitch += 
                    Random.Range(-clipData.randomPitchModifier,clipData.randomPitchModifier);
            }

            _audioSource.pitch = Mathf.Clamp(_audioSource.pitch, 0.01f, 3f);

            _audioSource.clip = clipData.audioClip;
            _audioSource.loop = clipData.loop;
            _isPlaying = true;
            _audioSource.Play();

            if (!_audioSource.loop)
            {
                _playbackCancellation = new CancellationTokenSource();
                _ = WaitForSoundEnd(_playbackCancellation.Token);
            }
        }

        private void LateUpdate()
        {
            if (_isPlaying && _followTarget != null)
                transform.position = _followTarget.position + _followOffset;
        }

        private async Task WaitForSoundEnd(CancellationToken cancellationToken)
        {
            try
            {
                do
                {
                    await Awaitable.NextFrameAsync(cancellationToken);
                }
                while (_isPlaying && (_audioSource.isPlaying || AudioListener.pause && !_audioSource.ignoreListenerPause));
                if (cancellationToken.IsCancellationRequested || !_isPlaying) return;

                _isPlaying = false;
                OnSoundFinished?.Invoke(this);
            }
            catch (OperationCanceledException)
            {
                // 정지하거나 풀에 반환된 재생의 완료 알림은 보내지 않는다.
            }
        }

        public void ForceStopSound()
        {
            bool wasPlaying = _isPlaying;
            StopPlayback();
            if (wasPlaying) OnSoundFinished?.Invoke(this);
        }

        private void StopPlayback()
        {
            _isPlaying = false;
            _followTarget = null;
            _followOffset = Vector3.zero;
            if (_playbackCancellation != null)
            {
                CancellationTokenSource cancellation = _playbackCancellation;
                _playbackCancellation = null;
                cancellation.Cancel();
                cancellation.Dispose();
            }

            if (_audioSource != null)
                _audioSource.Stop();
        }

        private void OnDisable() => StopPlayback();
        private void OnDestroy() => StopPlayback();

        public void ResetItem()
        {
            StopPlayback();
            _audioSource.clip = null;
            _audioSource.loop = false;
            _audioSource.volume = 1f;
            _audioSource.pitch = 1f;
            _audioSource.spatialBlend = 0f;
            _audioSource.minDistance = 2f;
            _audioSource.maxDistance = 20f;
            _audioSource.rolloffMode = AudioRolloffMode.Linear;
            _audioSource.dopplerLevel = 0f;
            _audioSource.outputAudioMixerGroup = null;
        }
    }
}
