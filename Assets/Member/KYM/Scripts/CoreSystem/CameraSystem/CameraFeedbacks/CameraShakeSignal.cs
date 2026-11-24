using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    public class CameraShakeSignal : ISignalSource6D
    {
        private readonly CameraShakeStep _step;
        private readonly float _intensity;
        private readonly float _timeOffset;
        private readonly Vector3 _seed;
        private readonly Camera _outputCamera;
        private readonly float _referenceOrthographicSize;
        private bool _isStopped;

        public float SignalDuration => _step.duration;

        public CameraShakeSignal(CameraShakeStep step, float intensity, float timeOffset,
            Camera outputCamera, float referenceOrthographicSize)
        {
            _step = step;
            _intensity = intensity;
            _timeOffset = timeOffset;
            _outputCamera = outputCamera;
            _referenceOrthographicSize = Mathf.Max(0.01f, referenceOrthographicSize);
            _seed = new Vector3(
                Random.Range(0f, 1000f),
                Random.Range(0f, 1000f),
                Random.Range(0f, 1000f));
        }

        public void GetSignal(float timeSinceSignalStart, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            if (_isStopped) return;

            float elapsedTime = timeSinceSignalStart + _timeOffset;
            if (elapsedTime >= _step.duration) return;

            float progress = Mathf.Clamp01(elapsedTime / _step.duration);
            float strength = _step.strength * _intensity * _step.intensityCurve.Evaluate(progress);
            // 확대할수록 이동량을 줄여 화면에서 보이는 흔들림 크기를 유지한다.
            if (_outputCamera != null && _outputCamera.orthographic)
                strength *= _outputCamera.orthographicSize / _referenceOrthographicSize;
            float noiseTime = elapsedTime * _step.frequency;
            Vector3 noise = new(
                SampleNoise(_seed.x, noiseTime),
                SampleNoise(_seed.y, noiseTime),
                SampleNoise(_seed.z, noiseTime));

            position = Vector3.Scale(noise, _step.axisWeight) * strength;
        }

        public void Stop() => _isStopped = true;

        private static float SampleNoise(float seed, float time)
        {
            return Mathf.PerlinNoise(seed, time) * 2f - 1f;
        }
    }
}
