using System;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Serialization;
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
        
        [SerializeField, Min(0f)] private float minScatterRadius = 0.75f;
        [FormerlySerializedAs("scatterRadius")]
        [SerializeField, Min(0f)] private float maxScatterRadius = 1.5f;
        [SerializeField, Min(0f)] private float scatterHeight = 0.8f;
        [SerializeField, Min(0.01f)] private float minScatterDuration = 0.5f;
        [FormerlySerializedAs("scatterDuration")]
        [SerializeField, Min(0.01f)] private float maxScatterDuration = 0.75f;
        [SerializeField, Min(0f)] private float minFollowSpeed = 8f;
        [FormerlySerializedAs("followSpeed")]
        [SerializeField, Min(0f)] private float maxFollowSpeed = 12f;
        [Tooltip("추적 속도가 초당 증가하는 양입니다. 단위는 m/s²입니다.")]
        [SerializeField, Min(0.01f)] private float followAcceleration = 20f;
        [SerializeField, Min(0f)] private float collectDistance = 0.2f;
        [SerializeField] private float targetHeight = 1f;
        
        public int Amount { get; private set; }
        public event Action<CoinPickup> OnCollectedCoin;

        private Vector3 _scatterStart;
        private Vector3 _scatterEnd;
        private float _scatterElapsed;
        private float _scatterDuration;
        private float _targetFollowSpeed;
        private float _currentFollowSpeed;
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
            
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(minScatterRadius, maxScatterRadius);
            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

            _scatterStart = position;
            _scatterEnd = position + new Vector3(offset.x, 0f, offset.y);
            _scatterElapsed = 0f;
            _scatterDuration = Random.Range(minScatterDuration, maxScatterDuration);
            _targetFollowSpeed = Random.Range(minFollowSpeed, maxFollowSpeed);
            _currentFollowSpeed = 0f;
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
            float progress = Mathf.Clamp01(_scatterElapsed / _scatterDuration);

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

            _currentFollowSpeed = Mathf.MoveTowards(
                _currentFollowSpeed, _targetFollowSpeed, followAcceleration * Time.deltaTime);
            Vector3 destination = _target.position + Vector3.up * targetHeight;
            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                _currentFollowSpeed * Time.deltaTime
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
            _currentFollowSpeed = 0f;
            _state = CoinState.Idle;
        }
    }
}
