using System;
using UnityEngine;
using UnityEngine.Splines;

namespace Member.KYM.Scripts.CoreSystem
{
    [DisallowMultipleComponent]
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
        [SerializeField] private Animator animator;

        private SplineAnimate _movement;
        private RestStop _nextStop;
        private float _arrivalTime;
        private float _departureTime;
        private bool _resting;
        private bool _landing;

        private void Start()
        {
            if (routes == null || routes.Length == 0) return;

            SplineContainer route = routes[UnityEngine.Random.Range(0, routes.Length)];
            if (route == null || route.Splines.Count == 0) return;

            if (animator == null) animator = GetComponentInChildren<Animator>();
            _movement = GetComponent<SplineAnimate>();
            _movement.Container = route;
            _movement.AnimationMethod = SplineAnimate.Method.Speed;
            _movement.Easing = SplineAnimate.EasingMode.None;
            _movement.StartOffset = 0f;
            _movement.MaxSpeed = speed;
            _movement.Loop = route.Spline.Closed ? SplineAnimate.LoopMode.Loop : SplineAnimate.LoopMode.PingPong;
            _movement.Restart(true);
            PlayAnimation(Flight);
            FindNextStop();
        }

        private void LateUpdate()
        {
            if (_nextStop == null) return;

            if (!_resting)
            {
                if (_movement.ElapsedTime < _arrivalTime) return;

                _movement.Pause();
                _movement.ElapsedTime = _arrivalTime;
                _resting = true;
                _landing = animator != null && animator.HasState(0, Land);
                if (_landing)
                    PlayAnimation(Land);
                else
                    BeginIdle();
                return;
            }

            if (_landing)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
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
            float period = pingPong ? duration * 2f : duration;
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
            if (animator != null && animator.HasState(0, state))
                animator.Play(state, 0, 0f);
        }
    }
}
