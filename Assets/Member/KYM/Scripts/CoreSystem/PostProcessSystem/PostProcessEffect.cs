using System;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;
using UnityEngine.Rendering;

namespace Member.KYM.Scripts.CoreSystem.PostProcessSystem
{
    [RequireComponent(typeof(Volume))]
    [DisallowMultipleComponent]
    public class PostProcessEffect : MonoBehaviour
    {
        private Volume _volume;
        private Guid _playbackId;
        private int _stepIndex;
        private double _startedAt;
        private float _duration;
        private float _weight;
        private AnimationCurve _curve;

        public VolumeProfile Profile => _volume.sharedProfile;

        public void Initialize()
        {
            _volume = GetComponent<Volume>();
            Stop();
        }

        public void Play(PlayPostProcessEvent request)
        {
            // 재사용되는 이벤트 객체는 보관하지 않고 재생에 필요한 값만 복사한다.
            _playbackId = request.PlaybackId;
            _stepIndex = request.StepIndex;
            _startedAt = request.StartedAt;
            _duration = request.Duration;
            _weight = request.Weight;
            _curve = request.Curve;
            _volume.enabled = true;
            _volume.weight = 0f;
            gameObject.SetActive(true);
            ApplyWeight();
        }

        private void LateUpdate() => ApplyWeight();

        private void ApplyWeight()
        {
            float elapsed = (float)(Time.unscaledTimeAsDouble - _startedAt);
            if (_duration <= 0f || elapsed >= _duration)
            {
                Stop();
                return;
            }
            _volume.weight = elapsed < 0f ? 0f : Mathf.Clamp01(_weight * _curve.Evaluate(elapsed / _duration));
        }

        public void Stop(Guid playbackId, int stepIndex)
        {
            // 이전 요청의 종료 이벤트가 새로 시작한 같은 PP를 끄지 않게 한다.
            if (_playbackId != playbackId || (stepIndex >= 0 && _stepIndex != stepIndex)) return;
            Stop();
        }

        public void Stop()
        {
            _volume.weight = 0f;
            _playbackId = Guid.Empty;
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (_volume != null) _volume.weight = 0f;
            _playbackId = Guid.Empty;
        }
    }
}
