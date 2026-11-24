using System;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Member.KYM.Scripts.CoreSystem.EffectSystem
{

    public class CoinPickup : AbstractMonoPoolable
    {
        private enum CoinState
        {
            Idle,
            Scattering,
            Following
        }
        
        [SerializeField, Min(0f)] private float scatterRadius = 1.5f;
        [SerializeField, Min(0f)] private float scatterHeight = 0.8f;
        [SerializeField, Min(0.01f)] private float scatterDuration = 0.35f;
        [SerializeField, Min(0f)] private float followSpeed = 12f;
        [SerializeField, Min(0f)] private float collectDistance = 0.2f;
        [SerializeField] private float targetHeight = 1f;
        
        public int Amount { get; private set; }
        public event Action<CoinPickup> OnCollectedCoin;

        private Vector3 _scatterStart;
        private Vector3 _scatterEnd;
        private float _scatterElapsed;
        private CoinState _state;
        private Transform _target;
        private TrailRenderer[] _trails;

        private void Awake()
        {
            _trails = GetComponentsInChildren<TrailRenderer>(true);
            foreach (TrailRenderer trail in _trails)
                trail.autodestruct = false;
            ResetTrails(false);
        }

        public void Spawn(int amount, Vector3 position, Transform target)
        {
            ResetTrails(false);
            Amount = amount;
            transform.position = position;
            _target = target;
            
            Vector2 offset = Random.insideUnitCircle * scatterRadius; //이 벡터값을 값 2개를 저장하는 느낌으로 쓸꺼다.

            _scatterStart = position;
            _scatterEnd = position + new Vector3(offset.x, 0f, offset.y);
            _scatterElapsed = 0f;
            _state = CoinState.Scattering;
            ResetTrails(true);
        }

        private void ResetTrails(bool emitting)
        {
            foreach (TrailRenderer trail in _trails)
            {
                trail.emitting = false;
                trail.Clear();
                trail.emitting = emitting;
            }
        }

        private void OnDisable() => ResetTrails(false);

        private void Update()
        {
            switch (_state)
            {
                case CoinState.Scattering:
                    UpdateScatter();
                    break;

                case CoinState.Following:
                    UpdateFollowing();
                    break;
            }
        }

        private void UpdateScatter()
        {
            _scatterElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(_scatterElapsed / scatterDuration);

            float horizontalProgress = 1f - (1f - progress) * (1f - progress);
            Vector3 position = Vector3.Lerp(
                _scatterStart, _scatterEnd, horizontalProgress);

            position.y += 4f * progress * (1f - progress) * scatterHeight;
            transform.position = position;

            if (progress >= 1f)
                _state = CoinState.Following;
        }

        private void UpdateFollowing()
        {
            if (_target == null) return;

            Vector3 destination = _target.position + Vector3.up * targetHeight;
            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                followSpeed * Time.deltaTime
            );

            float distanceSquared = (destination - transform.position).sqrMagnitude;
            if (distanceSquared > collectDistance * collectDistance) return;

            _state = CoinState.Idle;
            OnCollectedCoin?.Invoke(this);
        }

        public override void ResetItem()
        {
            ResetTrails(false);
            Amount = 0;
            _target = null;
            _state = CoinState.Idle;
        }
    }
}
