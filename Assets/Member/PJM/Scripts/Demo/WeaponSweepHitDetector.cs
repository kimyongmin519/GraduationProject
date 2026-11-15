using System;
using System.Collections.Generic;
using GGMLib.ModuleSystems;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.PJM.Scripts.Demo
{
    [DisallowMultipleComponent]
    public class WeaponSweepHitDetector : MonoBehaviour, IModule
    {
        [Header("검 궤적")]
        [SerializeField] private Collider sourceCollider;
        [SerializeField] private Transform bladeStart;
        [SerializeField] private Transform bladeEnd;
        [SerializeField, Min(0.001f)] private float bladeRadius = 0.05f;
        [SerializeField] private LayerMask hitLayers = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;
        [SerializeField] private string hitTag = "Collidable";
        [SerializeField] private bool drawTrajectory = true;

        [Tooltip("동일 콜라이더를 다시 감지할 수 있는 간격(초)입니다.")]
        [FormerlySerializedAs("sameColliderCooldown")]
        [SerializeField, Min(0f)] private float sameColliderInterval = 0.2f;

        public event Action<Collider, RaycastHit> HitDetected;

        public readonly struct BladeFrame
        {
            public readonly int Frame;
            public readonly float Time;
            public readonly Vector3 Start;
            public readonly Vector3 End;
            public readonly float Radius;

            public BladeFrame(Vector3 start, Vector3 end, float radius = 0f)
            {
                Frame = UnityEngine.Time.frameCount;
                Time = UnityEngine.Time.time;
                Start = start;
                End = end;
                Radius = radius;
            }
        }

        private readonly List<BladeFrame> _trajectory = new();
        private readonly Dictionary<Collider, float> _colliderCooldowns = new();
        private RaycastHit[] _castHits = new RaycastHit[16];
        private Collider[] _overlaps = new Collider[16];
        private bool _attacking;
        private Collider _sampledCollider;
        private BladeFrame _lastObservedFrame;
        private bool _hasObservedFrame;

        protected ModuleOwner Owner { get; private set; }

        public IReadOnlyList<BladeFrame> Trajectory => _trajectory;

        public Collider SourceCollider
        {
            get => sourceCollider;
            set => SetSourceCollider(value);
        }

        private bool HasValidSource => sourceCollider != null &&
            (sourceCollider is CapsuleCollider || (bladeStart != null && bladeEnd != null));

        public virtual void Initialize(ModuleOwner owner)
        {
            Owner = owner;
        }

        public void SetSourceCollider(Collider collider, Transform start = null, Transform end = null)
        {
            if (sourceCollider != null && sourceCollider != collider)
                sourceCollider.enabled = false;

            sourceCollider = collider;
            bladeStart = start;
            bladeEnd = end;
            SetSourceColliderEnabled(false);
            Physics.SyncTransforms();
            ResetTrajectory();
        }

        protected virtual void Awake()
        {
            if (sourceCollider != null && !HasValidSource)
                Debug.LogError("WeaponSweepHitDetector: CapsuleCollider가 아니면 Blade Start / Blade End가 필요합니다.", this);

            SetSourceColliderEnabled(false);
            ResetTrajectory();
        }

        protected virtual void Start()
        {
            if (sourceCollider != null)
                return;

            Transform weapons = transform.Find("Weapons");
            if (weapons != null)
                SetSourceCollider(weapons.GetComponentInChildren<Collider>(true), bladeStart, bladeEnd);
        }

        protected virtual void LateUpdate()
        {
            if (_sampledCollider != sourceCollider)
                ResetTrajectory();
            if (!HasValidSource)
            {
                _attacking = false;
                return;
            }

            bool active = sourceCollider.enabled && sourceCollider.gameObject.activeInHierarchy;
            if (active)
            {
                if (!_attacking)
                    StartRecording(true);
                CaptureFrame();
            }
            else if (_attacking)
            {
                CaptureFrame();
                _attacking = false;
            }

            _lastObservedFrame = ReadBladeFrame();
            _hasObservedFrame = true;
        }

        public void BeginAttack()
        {
            if (!isActiveAndEnabled || !HasValidSource)
                return;
            if (_sampledCollider != sourceCollider)
                ResetTrajectory();

            SetSourceColliderEnabled(true);
            StartRecording();
            CaptureFrame();
        }

        public void EndAttack()
        {
            if (_attacking && HasValidSource && _sampledCollider == sourceCollider)
                CaptureFrame();
            _attacking = false;
            SetSourceColliderEnabled(false);
        }

        private void ResetTrajectory()
        {
            _attacking = false;
            _trajectory.Clear();
            _sampledCollider = sourceCollider;
            _hasObservedFrame = false;
        }

        private void StartRecording(bool includePreviousFrame = false)
        {
            _trajectory.Clear();
            _attacking = true;
            if (includePreviousFrame && _hasObservedFrame &&
                _lastObservedFrame.Frame >= Time.frameCount - 1)
                _trajectory.Add(_lastObservedFrame);
        }

        private BladeFrame ReadBladeFrame()
        {
            if (sourceCollider is CapsuleCollider capsule)
            {
                Vector3 axis = capsule.direction == 0 ? Vector3.right
                    : capsule.direction == 1 ? Vector3.up : Vector3.forward;
                Vector3 scale = capsule.transform.lossyScale;
                float axialScale = Mathf.Abs(capsule.direction == 0 ? scale.x
                    : capsule.direction == 1 ? scale.y : scale.z);
                float radius = SweepRadius;
                Vector3 center = capsule.transform.TransformPoint(capsule.center);
                Vector3 direction = capsule.transform.TransformDirection(axis).normalized;
                float halfSegment = Mathf.Max(0f, capsule.height * axialScale * 0.5f - radius);
                Vector3 offset = direction * halfSegment;
                return new BladeFrame(center - offset, center + offset, radius);
            }

            return new BladeFrame(bladeStart.position, bladeEnd.position, SweepRadius);
        }

        private float SweepRadius
        {
            get
            {
                if (sourceCollider == null)
                    return Mathf.Max(bladeRadius, 0.001f);

                if (sourceCollider is CapsuleCollider capsule)
                {
                    Vector3 scale = capsule.transform.lossyScale;
                    float radialScale = capsule.direction == 0 ? Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z))
                        : capsule.direction == 1 ? Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z))
                        : Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
                    return Mathf.Max(capsule.radius * radialScale, 0.001f);
                }

                if (sourceCollider is SphereCollider sphere)
                {
                    Vector3 scale = sphere.transform.lossyScale;
                    float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
                    return Mathf.Max(sphere.radius * maxScale, 0.001f);
                }

                Vector3 size = sourceCollider is BoxCollider box
                    ? Vector3.Scale(box.size, Abs(sourceCollider.transform.lossyScale))
                    : sourceCollider.bounds.size;
                return Mathf.Max(Middle(size.x, size.y, size.z) * 0.5f, 0.001f);
            }
        }

        private void CaptureFrame()
        {
            BladeFrame current = ReadBladeFrame();
            BladeFrame previous = _trajectory.Count > 0 ? _trajectory[^1] : current;
            _trajectory.Add(current);
            Physics.SyncTransforms();
            DetectFrame(previous, current);
        }

        private void DetectFrame(BladeFrame previous, BladeFrame current)
        {
            float length = Mathf.Max(Vector3.Distance(previous.Start, previous.End),
                Vector3.Distance(current.Start, current.End));
            float spacing = SweepRadius * 0.5f;
            int segments = Mathf.Max(1, Mathf.CeilToInt(length / spacing));
            float angle = Vector3.Angle(previous.End - previous.Start, current.End - current.Start) * Mathf.Deg2Rad;
            float travel = Mathf.Max(Vector3.Distance(previous.Start, current.Start),
                Vector3.Distance(previous.End, current.End)) + angle * length;
            int steps = Mathf.Max(1, Mathf.CeilToInt(travel / spacing));
            BladeFrame fromFrame = previous;

            for (int step = 1; step <= steps; step++)
            {
                float progress = step / (float)steps;
                Vector3 start = Vector3.Lerp(previous.Start, current.Start, progress);
                Vector3 blade = Vector3.Slerp(previous.End - previous.Start,
                    current.End - current.Start, progress);
                var toFrame = new BladeFrame(start, start + blade, SweepRadius);

                for (int i = 0; i <= segments; ++i)
                {
                    float t = i / (float)segments;
                    Vector3 from = Vector3.Lerp(fromFrame.Start, fromFrame.End, t);
                    Vector3 to = Vector3.Lerp(toFrame.Start, toFrame.End, t);
                    CheckOverlap(from);
                    SweepPoint(from, to);
                    CheckOverlap(to);
                }

                fromFrame = toFrame;
            }
        }

        private void SweepPoint(Vector3 from, Vector3 to)
        {
            Vector3 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 0.00001f)
                return;

            int count;
            while (true)
            {
                count = Physics.SphereCastNonAlloc(from, SweepRadius, delta / distance, _castHits,
                    distance, hitLayers, triggerInteraction);
                if (count < _castHits.Length)
                    break;
                Array.Resize(ref _castHits, _castHits.Length * 2);
            }

            for (int i = 0; i < count; ++i)
            {
                Collider other = _castHits[i].collider;
                if (!CanHit(other))
                    continue;

                float travel = Mathf.Clamp(_castHits[i].distance, 0f, distance);
                Vector3 origin = from + delta / distance * travel;
                if (TryGetSurface(other, origin, -delta.normalized, out RaycastHit surface))
                    ReportHit(other, surface);
                else
                    ReportHit(other, _castHits[i]);
            }
        }

        private void CheckOverlap(Vector3 origin)
        {
            int count;
            while (true)
            {
                count = Physics.OverlapSphereNonAlloc(origin, SweepRadius, _overlaps,
                    hitLayers, triggerInteraction);
                if (count < _overlaps.Length)
                    break;
                Array.Resize(ref _overlaps, _overlaps.Length * 2);
            }

            for (int i = 0; i < count; ++i)
            {
                Collider other = _overlaps[i];
                if (!CanHit(other))
                    continue;
                if (TryGetSurface(other, origin, -transform.forward, out RaycastHit surface))
                    ReportHit(other, surface);
            }
        }

        private bool CanHit(Collider other)
        {
            return other != null && other != sourceCollider &&
                !other.transform.IsChildOf(transform.root) &&
                (!_colliderCooldowns.TryGetValue(other, out float nextTime) || Time.time >= nextTime) &&
                other.CompareTag(hitTag);
        }

        private void ReportHit(Collider other, RaycastHit hit)
        {
            if (!CanHit(other))
                return;

            _colliderCooldowns[other] = Time.time + Mathf.Max(0f, sameColliderInterval);
            HitDetected?.Invoke(other, hit);
        }

        private bool TryGetSurface(Collider other, Vector3 origin, Vector3 fallback, out RaycastHit hit)
        {
            Vector3 normal = origin - other.ClosestPointOnBounds(origin);
            float reach = Vector3.Distance(origin, other.bounds.center) + other.bounds.extents.magnitude + 1f;
            if (normal.sqrMagnitude < 0.000001f)
            {
                hit = default;
                float nearest = float.PositiveInfinity;
                for (int axis = 0; axis < 6; axis++)
                {
                    Vector3 direction = axis < 2 ? Vector3.right : axis < 4 ? Vector3.up : Vector3.forward;
                    if ((axis & 1) != 0)
                        direction = -direction;
                    if (!other.Raycast(new Ray(origin + direction * reach, -direction),
                            out RaycastHit candidate, reach * 2f))
                        continue;

                    float distance = (candidate.point - origin).sqrMagnitude;
                    if (distance >= nearest)
                        continue;
                    nearest = distance;
                    hit = candidate;
                }

                if (!float.IsPositiveInfinity(nearest))
                    return true;
            }

            if (normal.sqrMagnitude < 0.000001f)
                normal = origin - other.bounds.center;
            if (normal.sqrMagnitude < 0.000001f)
                normal = fallback;
            normal.Normalize();
            return other.Raycast(new Ray(origin + normal * reach, -normal), out hit, reach * 2f);
        }

        private void SetSourceColliderEnabled(bool enabled)
        {
            if (sourceCollider == null || sourceCollider.enabled == enabled)
                return;
            sourceCollider.enabled = enabled;
            Physics.SyncTransforms();
        }

        private static Vector3 Abs(Vector3 value) =>
            new(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));

        private static float Middle(float a, float b, float c) =>
            a + b + c - Mathf.Min(a, b, c) - Mathf.Max(a, b, c);

        protected virtual void OnDisable()
        {
            SetSourceColliderEnabled(false);
            _attacking = false;
            _hasObservedFrame = false;
            _colliderCooldowns.Clear();
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawTrajectory)
                return;

            Gizmos.color = Color.yellow;
            for (int i = 0; i < _trajectory.Count; ++i)
            {
                BladeFrame frame = _trajectory[i];
                Vector3 direction = (frame.End - frame.Start).normalized;
                Gizmos.DrawLine(frame.Start - direction * frame.Radius,
                    frame.End + direction * frame.Radius);
                if (i <= 0)
                    continue;
                Gizmos.DrawLine(_trajectory[i - 1].Start, frame.Start);
                Gizmos.DrawLine(_trajectory[i - 1].End, frame.End);
            }
        }
    }
}
