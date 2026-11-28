using UnityEngine;

namespace GGMLib.SoundSystem
{
    public sealed class AudioEffectEnvelope
    {
        private readonly float _strength;
        private readonly float _attack;
        private readonly float _hold;
        private readonly float _release;
        private float _elapsed;

        public bool IsComplete => _elapsed >= _attack + _hold + _release;
        public float Value
        {
            get
            {
                if (_elapsed < _attack)
                    return _strength * Mathf.SmoothStep(0f, 1f, _elapsed / _attack);
                if (_elapsed < _attack + _hold) return _strength;
                if (_release <= 0f) return 0f;
                return _strength * (1f - Mathf.SmoothStep(0f, 1f, (_elapsed - _attack - _hold) / _release));
            }
        }

        public AudioEffectEnvelope(float strength, float attack, float hold, float release)
        {
            _strength = Mathf.Clamp01(strength);
            _attack = Mathf.Max(0f, attack);
            _hold = Mathf.Max(0f, hold);
            _release = Mathf.Max(0f, release);
        }

        public void Tick(float deltaTime) => _elapsed += Mathf.Max(0f, deltaTime);
    }
}
