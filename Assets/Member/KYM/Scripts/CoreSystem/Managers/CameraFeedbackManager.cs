using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Managers
{
    [DisallowMultipleComponent]
    public class CameraFeedbackManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;

        private readonly List<CameraFeedbackPlayback> _playbacks = new();
        private readonly Queue<(bool play, CameraFeedbackRequestData request, Guid stopId)> _requests = new();

        private readonly Dictionary<CameraFeedbackSO, double> _lastPlayTimes = new();

        private void OnEnable()
        {
            cameraChannel.AddListener<PlayCameraFeedbackEvent>(HandleFeedbackPlay);
            cameraChannel.AddListener<StopCameraFeedbackEvent>(HandleFeedbackStop);
            SceneManager.activeSceneChanged += HandleSceneChanged;
        }
        
        private void OnDisable()
        {
            cameraChannel.RemoveListener<PlayCameraFeedbackEvent>(HandleFeedbackPlay);
            cameraChannel.RemoveListener<StopCameraFeedbackEvent>(HandleFeedbackStop);
            SceneManager.activeSceneChanged -= HandleSceneChanged;

            StopAll();
        }
        
        private void HandleFeedbackPlay(PlayCameraFeedbackEvent evt)
        {
            _requests.Enqueue((true, new CameraFeedbackRequestData(evt), Guid.Empty));
        }
        private void HandleFeedbackStop(StopCameraFeedbackEvent evt)
        {
            _requests.Enqueue((false, default, evt.PlaybackId));
        }

        private void Update()
        {
            double currentTime = Time.unscaledTimeAsDouble;
            //실제 시간을 써야 매니저의 시간이 흐르기 때문에 피드백 처리가 잘 된다.

            while (_requests.Count > 0)
            {
                var request = _requests.Dequeue();

                if (request.play)
                    Play(request.request, currentTime);
                else
                    Stop(request.stopId);
            }

            for (int i = _playbacks.Count - 1; i >= 0; i--)
            {
                CameraFeedbackPlayback playback = _playbacks[i];
                playback.Tick(currentTime, cameraChannel);

                if (playback.IsFinished)
                    _playbacks.RemoveAt(i);
            }
        }

        private void Play(CameraFeedbackRequestData request, double currentTime)
        {
            CameraFeedbackSO preset = request.Preset;

            if (preset == null || preset.steps.Length == 0) return;

            if (_lastPlayTimes.TryGetValue(preset, out double lastTime)
                && currentTime - lastTime < preset.cooldown)
                return;

            bool isPlaying = _playbacks.Exists(playback => playback.Preset == preset);

            if (isPlaying)
            {
                if (preset.replayMode == FeedbackReplayMode.IgnoreWhilePlaying)
                    return; //이 프리셋 리플레이 모드는 같은 프리셋이 재생 중일 경우 무시

                if (preset.replayMode == FeedbackReplayMode.Restart) //얘는 재시작
                {
                    for (int i = _playbacks.Count - 1; i >= 0; i--)
                    {
                        if (_playbacks[i].Preset != preset) continue;
                        
                        _playbacks[i].Stop(cameraChannel);
                        _playbacks.RemoveAt(i);
                    }
                }

            }

            _lastPlayTimes[preset] = currentTime;
            _playbacks.Add(new CameraFeedbackPlayback(request, currentTime));
        }
        private void Stop(Guid playbackId)
        {
            for (int i = _playbacks.Count - 1; i >= 0; i--)
            {
                if (_playbacks[i].PlaybackId != playbackId) continue;

                _playbacks[i].Stop(cameraChannel);
                _playbacks.RemoveAt(i);
            }
        }

        private void StopAll()
        {
            _requests.Clear();

            foreach (CameraFeedbackPlayback playback in _playbacks)
                playback.Stop(cameraChannel);

            _playbacks.Clear();
            _lastPlayTimes.Clear();
        }

        private void HandleSceneChanged(Scene previous, Scene current)
        {
            StopAll();
        }
        

    }
}
