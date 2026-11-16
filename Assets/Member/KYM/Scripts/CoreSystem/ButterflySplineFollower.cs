using System;
using UnityEngine;
using UnityEngine.Splines;

namespace Member.KYM.Scripts.CoreSystem
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(SplineAnimate))]
    public class ButterflySplineFollower : MonoBehaviour
    {
        [Serializable]
        private class RestStop
        {
            public SplineContainer route;
            [Tooltip("경로 시작부터의 거리 비율입니다.")]
            [Range(0.01f, 0.99f)] public float progress = 0.5f;
            [Min(0f)] public float waitTime = 2f;
        }

        private static readonly int Flight = Animator.StringToHash("Base Layer.WALK");
        private static readonly int Land = Animator.StringToHash("Base Layer.LAND");
        private static readonly int Idle = Animator.StringToHash("Base Layer.IDLE");

        [Tooltip("각 동선을 별도의 스플라인 컨테이너로 등록합니다.")]
        [SerializeField] private SplineContainer[] routes;
        [SerializeField, Min(0.01f)] private float speed = 2f;
        [SerializeField] private RestStop[] restStops = Array.Empty<RestStop>();
        private Animator _animator;

        private SplineAnimate _movement;
        private Vector3 _spawnPosition;
        private Vector3 _previousPosition;
        private SplineContainer _pendingRoute;
        private float _routeEndTime;
        private RestStop _nextStop;
        private float _arrivalTime;
        private float _departureTime;
        private bool _resting;
        private bool _landing;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spawnPosition = transform.position;
        }

        private void Start()
        {
            if (routes == null || routes.Length == 0) return;

            SplineContainer route = FindClosestRoute(out float startProgress, out Vector3 startPosition);
            if (route == null) return;

            if (_animator == null) _animator = GetComponentInChildren<Animator>();
            _movement = GetComponent<SplineAnimate>();
            _movement.AnimationMethod = SplineAnimate.Method.Speed;
            _movement.Easing = SplineAnimate.EasingMode.None;
            _movement.StartOffset = 0f;
            _movement.Alignment = SplineAnimate.AlignmentMode.None;
            StartRoute(route, startProgress, startPosition);
            _previousPosition = transform.position;
            PlayAnimation(Flight);
        }

        private void StartRoute(SplineContainer route, float startProgress, Vector3 startPosition)
        {
            _movement.Container = route;
            _movement.MaxSpeed = speed;
            _movement.Loop = route.Spline.Closed ? SplineAnimate.LoopMode.Loop : SplineAnimate.LoopMode.PingPong;
            _movement.Restart(false);
            _movement.ElapsedTime = startProgress * _movement.Duration;
            transform.position = startPosition;
            _routeEndTime = _movement.ElapsedTime + GetRoutePeriod();
            _movement.Play();
            FindNextStop();
        }

        private SplineContainer FindClosestRoute(out float startProgress, out Vector3 startPosition)
        {
            SplineContainer closestRoute = null;
            float closestDistance = float.PositiveInfinity;
            startProgress = 0f;
            startPosition = _spawnPosition;

            foreach (SplineContainer route in routes)
            {
                if (route == null || route.Splines.Count == 0) continue;

                var path = new SplinePath<Spline>(route.Splines);
                float length = path.GetLength();
                if (length <= 0f) continue;

                float distanceAlongPath = 0f;
                int knotCount = path.Count;
                for (int i = 0; i < knotCount; i++)
                {
                    Vector3 knotPosition = route.transform.TransformPoint(path[i].Position);
                    float distance = (knotPosition - _spawnPosition).sqrMagnitude;
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestRoute = route;
                        startProgress = Mathf.Clamp01(distanceAlongPath / length);
                        startPosition = knotPosition;
                    }

                    if (i < knotCount - 1)
                        distanceAlongPath += path.GetCurveLength(i);
                }
            }

            return closestRoute;
        }

        private void LateUpdate()
        {
            if (_movement == null) return;

            if (_pendingRoute != null)
            {
                Vector3 startPosition = _pendingRoute.transform.TransformPoint(_pendingRoute.Spline[0].Position);
                transform.position = Vector3.MoveTowards(transform.position, startPosition, speed * Time.deltaTime);
                if (transform.position == startPosition)
                {
                    StartRoute(_pendingRoute, 0f, startPosition);
                    _pendingRoute = null;
                }
            }
            else
            {
                UpdateRestStop();
                if (!_resting && _movement.ElapsedTime >= _routeEndTime)
                    ChooseNextRoute();
            }

            Vector3 position = transform.position;
            Vector3 direction = position - _previousPosition;
            _previousPosition = position;

            if (direction.sqrMagnitude > 0.00000001f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        private void ChooseNextRoute()
        {
            int candidateCount = 0;
            foreach (SplineContainer route in routes)
            {
                if (route == null || route.Splines.Count == 0
                    || route.Spline.Count == 0 || new SplinePath<Spline>(route.Splines).GetLength() <= 0f)
                    continue;

                if (UnityEngine.Random.Range(0, ++candidateCount) == 0)
                    _pendingRoute = route;
            }

            if (_pendingRoute == null)
            {
                _routeEndTime = float.PositiveInfinity;
                return;
            }

            if (_pendingRoute == _movement.Container)
            {
                _pendingRoute = null;
                _routeEndTime += GetRoutePeriod();
                return;
            }

            _movement.Pause();
            _movement.ElapsedTime = _routeEndTime;
        }

        private float GetRoutePeriod() =>
            _movement.Duration * (_movement.Loop == SplineAnimate.LoopMode.PingPong ? 2f : 1f);

        private void UpdateRestStop()
        {
            if (_nextStop == null) return;

            if (!_resting)
            {
                if (_movement.ElapsedTime < _arrivalTime || _arrivalTime > _routeEndTime) return;

                _movement.Pause();
                _movement.ElapsedTime = _arrivalTime;
                _resting = true;
                _landing = _animator != null && _animator.HasState(0, Land);
                if (_landing)
                    PlayAnimation(Land);
                else
                    BeginIdle();
                return;
            }

            if (_landing)
            {
                AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
                if (state.fullPathHash != Land || state.normalizedTime < 1f) return;
                BeginIdle();
            }

            if (Time.time < _departureTime) return;

            _resting = false;
            PlayAnimation(Flight);
            _movement.Play();
            FindNextStop();
        }

        private void BeginIdle()
        {
            _landing = false;
            _departureTime = Time.time + _nextStop.waitTime;
            PlayAnimation(Idle);
        }

        private void FindNextStop()
        {
            _nextStop = null;
            _arrivalTime = float.PositiveInfinity;
            float duration = _movement.Duration;
            if (duration <= 0f) return;

            bool pingPong = _movement.Loop == SplineAnimate.LoopMode.PingPong;
            float period = GetRoutePeriod();
            float elapsed = _movement.ElapsedTime;
            float cycleStart = Mathf.Floor(elapsed / period) * period;

            foreach (RestStop stop in restStops)
            {
                if (stop.route != _movement.Container) continue;

                float forward = stop.progress * duration;
                ConsiderStop(stop, cycleStart + forward);
                if (pingPong) ConsiderStop(stop, cycleStart + period - forward);
            }

            void ConsiderStop(RestStop stop, float arrival)
            {
                if (arrival <= elapsed) arrival += period;
                if (arrival >= _arrivalTime) return;

                _nextStop = stop;
                _arrivalTime = arrival;
            }
        }

        private void PlayAnimation(int state)
        {
            if (_animator != null && _animator.HasState(0, state))
                _animator.Play(state, 0, 0f);
        }
    }
}
