using System;
using System.Collections.Generic;
using GGMLib.ModuleSystems;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.PJM.Scripts.Combat
{
    [DisallowMultipleComponent]
    public class WeaponSweepHitDetector : MonoBehaviour, IModule
    {
        [Header("검 궤적")]
        [SerializeField] private Collider sourceCollider;
        [SerializeField] private Transform bladeStart;
        [SerializeField] private Transform bladeEnd;

        [Header("다중 판정 콜라이더")]
        [SerializeField] private Collider[] sourceColliders = Array.Empty<Collider>();
        [SerializeField, Min(0.001f)] private float bladeRadius = 0.05f;
        [SerializeField] private LayerMask hitLayers = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;
        [Tooltip("비워 두면 레이어만으로 판정 대상을 선택합니다.")]
        [SerializeField] private string hitTag = "Collidable";
        [SerializeField] private bool drawTrajectory = true;

        [FormerlySerializedAs("sameColliderCooldown")]
        [SerializeField, Min(0f)] private float sameColliderInterval = 0.2f;

        public event Action<Collider, RaycastHit> OnHitDetected;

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

        private sealed class HitSource
        {
            public readonly Collider Collider;
            public readonly Transform Start;
            public readonly Transform End;
            public readonly List<BladeFrame> Trajectory = new();
            public readonly Dictionary<Collider, float> Cooldowns = new();
            public bool Attacking;
            public BladeFrame LastObservedFrame;
            public bool HasObservedFrame;

            public bool IsValid => Collider != null && (Collider is CapsuleCollider || Collider is SphereCollider
                || Start != null && End != null);

            public HitSource(Collider collider, Transform start = null, Transform end = null)
            {
                Collider = collider;
                Start = start;
                End = end;
            }
        }

        private readonly List<HitSource> _sources = new();
        private RaycastHit[] _castHits = new RaycastHit[16];
        private Collider[] _overlaps = new Collider[16];

        protected ModuleOwner Owner { get; private set; }

        public int SourceCount => _sources.Count;
        public IReadOnlyList<BladeFrame> Trajectory => GetTrajectory(0);
        public IReadOnlyList<BladeFrame> GetTrajectory(int index)
            => index >= 0 && index < _sources.Count ? _sources[index].Trajectory : Array.Empty<BladeFrame>();

        public Collider SourceCollider
        {
            get => sourceCollider;
            set => SetSourceCollider(value);
        }

        public virtual void Initialize(ModuleOwner owner)
        {
            Owner = owner;
        }

        public void SetSourceCollider(Collider collider, Transform start = null, Transform end = null)
        {
            ClearSources();
            sourceCollider = collider;
            bladeStart = start;
            bladeEnd = end;
            sourceColliders = Array.Empty<Collider>();
            if (collider != null) AddSource(new HitSource(collider, start, end));
            Physics.SyncTransforms();
        }

        public void SetSourceColliders(params Collider[] colliders)
        {
            ClearSources();
            sourceColliders = colliders ?? Array.Empty<Collider>();
            sourceCollider = sourceColliders.Length > 0 ? sourceColliders[0] : null;
            bladeStart = bladeEnd = null;
            foreach (Collider collider in sourceColliders) AddSource(new HitSource(collider));
            Physics.SyncTransforms();
        }

        private void AddSource(HitSource source)
        {
            _sources.Add(source);
            if (source.Collider == null) return;
            source.Collider.enabled = false;
            if (!source.IsValid)
                Debug.LogError("판정 소스에는 캡슐·구 콜라이더 또는 시작·끝 지점이 필요합니다.", this);
        }

        private void ClearSources()
        {
            foreach (HitSource source in _sources)
                if (source.Collider != null) source.Collider.enabled = false;
            _sources.Clear();
        }

        protected virtual void Awake()
        {
            if (sourceColliders.Length > 0) SetSourceColliders(sourceColliders);
            else SetSourceCollider(sourceCollider, bladeStart, bladeEnd);
        }

        protected virtual void Start()
        {
            if (_sources.Count > 0) return;
            Transform weapons = transform.Find("Weapons");
            if (weapons != null)
                SetSourceCollider(weapons.GetComponentInChildren<Collider>(true), bladeStart, bladeEnd);
        }

        protected virtual void LateUpdate()
        {
            if (_sources.Count == 1 && _sources[0].Collider != sourceCollider)
                SetSourceCollider(sourceCollider, bladeStart, bladeEnd);

            foreach (var source in _sources)
            {
                if (!source.IsValid)
                {
                    source.Attacking = false;
                    continue;
                }
                bool active = source.Collider.enabled && source.Collider.gameObject.activeInHierarchy;
                if (active)
                {
                    if (!source.Attacking) StartRecording(source, true);
                    CaptureFrame(source);
                }
                else if (source.Attacking)
                {
                    CaptureFrame(source);
                    source.Attacking = false;
                }
                source.LastObservedFrame = ReadBladeFrame(source);
                source.HasObservedFrame = true;
            }
        }

        public void BeginAttack()
        {
            for (int i = 0; i < _sources.Count; i++) BeginHitSource(i);
        }

        public void EndAttack()
        {
            for (int i = 0; i < _sources.Count; i++) EndHitSource(i);
        }

        public void CancelAttack()
        {
            foreach (HitSource source in _sources)
            {
                source.Attacking = false;
                SetSourceColliderEnabled(source, false);
            }
        }

        public void BeginHitSource(int index)
        {
            if (!enabled || index < 0 || index >= _sources.Count) return;
            HitSource source = _sources[index];
            if (!source.IsValid || !source.Collider.gameObject.activeInHierarchy || source.Attacking) return;
            SetSourceColliderEnabled(source, true);
            StartRecording(source);
            CaptureFrame(source);
        }

        public void EndHitSource(int index)
        {
            if (index < 0 || index >= _sources.Count) return;
            HitSource source = _sources[index];
            bool capture = source.Attacking && source.IsValid;
            source.Attacking = false;
            if (capture) CaptureFrame(source);
            SetSourceColliderEnabled(source, false);
        }

        private void StartRecording(HitSource source, bool includePreviousFrame = false)
        {
            source.Trajectory.Clear();
            source.Cooldowns.Clear();
            source.Attacking = true;
            if (includePreviousFrame && source.HasObservedFrame && source.LastObservedFrame.Frame >= Time.frameCount - 1)
                source.Trajectory.Add(source.LastObservedFrame);
        }

        private BladeFrame ReadBladeFrame(HitSource source)
        {
            if (source.Collider is CapsuleCollider capsule)
            {
                Vector3 axis = capsule.direction == 0 ? Vector3.right
                    : capsule.direction == 1 ? Vector3.up : Vector3.forward;
                Vector3 scale = capsule.transform.lossyScale;
                float axialScale = Mathf.Abs(capsule.direction == 0 ? scale.x
                    : capsule.direction == 1 ? scale.y : scale.z);
                float radius = GetSweepRadius(source);
                Vector3 center = capsule.transform.TransformPoint(capsule.center);
                Vector3 direction = capsule.transform.TransformDirection(axis).normalized;
                float halfSegment = Mathf.Max(0f, capsule.height * axialScale * 0.5f - radius);
                Vector3 offset = direction * halfSegment;
                return new BladeFrame(center - offset, center + offset, radius);
            }

            if (source.Collider is SphereCollider sphere)
            {
                Vector3 center = sphere.transform.TransformPoint(sphere.center);
                return new BladeFrame(center, center, GetSweepRadius(source));
            }
            return new BladeFrame(source.Start.position, source.End.position, GetSweepRadius(source));
        }

        private float GetSweepRadius(HitSource source)
        {
            Collider collider = source.Collider;
            if (collider == null)
                return Mathf.Max(bladeRadius, 0.001f);

            if (collider is CapsuleCollider capsule)
            {
                Vector3 scale = capsule.transform.lossyScale;
                float radialScale = capsule.direction == 0 ? Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z))
                    : capsule.direction == 1 ? Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z))
                    : Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
                return Mathf.Max(capsule.radius * radialScale, 0.001f);
            }

            if (collider is SphereCollider sphere)
            {
                Vector3 scale = sphere.transform.lossyScale;
                float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
                return Mathf.Max(sphere.radius * maxScale, 0.001f);
            }

            Vector3 size = collider is BoxCollider box
                ? Vector3.Scale(box.size, Abs(collider.transform.lossyScale))
                : collider.bounds.size;
            return Mathf.Max(Middle(size.x, size.y, size.z) * 0.5f, 0.001f);
        }

        private void CaptureFrame(HitSource source)
        {
            BladeFrame current = ReadBladeFrame(source);
            BladeFrame previous = source.Trajectory.Count > 0 ? source.Trajectory[^1] : current;
            source.Trajectory.Add(current);
            Physics.SyncTransforms();
            DetectFrame(source, previous, current);
        }

        private void DetectFrame(HitSource source, BladeFrame previous, BladeFrame current)
        {
            float length = Mathf.Max(Vector3.Distance(previous.Start, previous.End),
                Vector3.Distance(current.Start, current.End));
            float radius = current.Radius;
            float spacing = radius * 0.5f;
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
                var toFrame = new BladeFrame(start, start + blade, radius);

                for (int i = 0; i <= segments; ++i)
                {
                    float t = i / (float)segments;
                    Vector3 from = Vector3.Lerp(fromFrame.Start, fromFrame.End, t);
                    Vector3 to = Vector3.Lerp(toFrame.Start, toFrame.End, t);
                    CheckOverlap(source, from, radius);
                    SweepPoint(source, from, to, radius);
                    CheckOverlap(source, to, radius);
                }

                fromFrame = toFrame;
            }
        }

        private void SweepPoint(HitSource source, Vector3 from, Vector3 to, float radius)
        {
            Vector3 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 0.00001f)
                return;

            int count;
            while (true)
            {
                count = Physics.SphereCastNonAlloc(from, radius, delta / distance, _castHits,
                    distance, hitLayers, triggerInteraction);
                if (count < _castHits.Length)
                    break;
                Array.Resize(ref _castHits, _castHits.Length * 2);
            }

            for (int i = 0; i < count; ++i)
            {
                Collider other = _castHits[i].collider;
                if (!CanHit(source, other))
                    continue;

                float travel = Mathf.Clamp(_castHits[i].distance, 0f, distance);
                Vector3 origin = from + delta / distance * travel;
                ReportHit(source, other,
                    TryGetSurface(other, origin, -delta.normalized, out RaycastHit surface) ? surface : _castHits[i]);
            }
        }

        private void CheckOverlap(HitSource source, Vector3 origin, float radius)
        {
            int count;
            while (true)
            {
                count = Physics.OverlapSphereNonAlloc(origin, radius, _overlaps,
                    hitLayers, triggerInteraction);
                if (count < _overlaps.Length)
                    break;
                Array.Resize(ref _overlaps, _overlaps.Length * 2);
            }

            for (int i = 0; i < count; ++i)
            {
                Collider other = _overlaps[i];
                if (!CanHit(source, other))
                    continue;
                if (TryGetSurface(other, origin, -transform.forward, out RaycastHit surface))
                    ReportHit(source, other, surface);
            }
        }

        private bool CanHit(HitSource source, Collider other)
        {
            if (other == null || other.transform.IsChildOf(Owner != null ? Owner.transform : transform.root)
                || (!string.IsNullOrEmpty(hitTag) && !other.CompareTag(hitTag))) return false;
            foreach (HitSource candidate in _sources)
                if (candidate.Collider == other) return false;
            return !source.Cooldowns.TryGetValue(other, out float nextTime) || Time.time >= nextTime;
        }

        private void ReportHit(HitSource source, Collider other, RaycastHit hit)
        {
            if (!CanHit(source, other))
                return;

            source.Cooldowns[other] = Time.time + Mathf.Max(0f, sameColliderInterval);
            OnHitDetected?.Invoke(other, hit);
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

        private void SetSourceColliderEnabled(HitSource source, bool toggle)
        {
            if (source.Collider == null || source.Collider.enabled == toggle)
                return;
            source.Collider.enabled = toggle;
            Physics.SyncTransforms();
        }

        private static Vector3 Abs(Vector3 value) =>
            new(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));

        private static float Middle(float a, float b, float c) =>
            a + b + c - Mathf.Min(a, b, c) - Mathf.Max(a, b, c);

        protected virtual void OnDisable()
        {
            foreach (HitSource source in _sources)
            {
                SetSourceColliderEnabled(source, false);
                source.Attacking = false;
                source.HasObservedFrame = false;
                source.Cooldowns.Clear();
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawTrajectory)
                return;

            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;
            Gizmos.matrix = Matrix4x4.identity;
            for (int sourceIndex = 0; sourceIndex < _sources.Count; sourceIndex++)
            {
                HitSource source = _sources[sourceIndex];
                var trajectory = source.Trajectory;
                Gizmos.color = sourceIndex % 2 == 0 ? Color.yellow : Color.cyan;
                Vector3 previousCenter = default;
                for (int i = 0; i < trajectory.Count; ++i)
                {
                    BladeFrame frame = trajectory[i];
                    Vector3 center = (frame.Start + frame.End) * 0.5f;
                    Vector3 direction = frame.End - frame.Start;
                    if (source.Collider is CapsuleCollider || source.Collider is SphereCollider)
                    {
                        direction = direction.sqrMagnitude > 0.000001f ? direction.normalized : Vector3.up;
                        Gizmos.DrawLine(frame.Start - direction * frame.Radius,
                            frame.End + direction * frame.Radius);
                    }
                    else
                        Gizmos.DrawLine(frame.Start, frame.End);

                    if (i > 0) Gizmos.DrawLine(previousCenter, center);
                    previousCenter = center;
                }
            }
            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
    }
}
