using System;
using System.Collections;
using System.Collections.Generic;
using GGMLib.ObjectPool.Runtime;
using LitMotion;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.PJM.Scripts.Feedback;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace Member.PJM.Scripts.Demo
{
    public class SparkTest : MonoBehaviour
    {
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO sparkParticle;
        [SerializeField] private Collider sourceCollider;
        [SerializeField] private float surfaceOffset = 0.01f;
        [Header("검 궤적")]
        [SerializeField] private Transform bladeStart;
        [SerializeField] private Transform bladeEnd;
        [SerializeField, Min(0.001f)] private float bladeRadius = 0.05f;
        [SerializeField] private LayerMask hitLayers = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;
        [SerializeField] private string hitTag = "Collidable";
        [SerializeField] private bool drawTrajectory = true;
        [SerializeField, Min(0.01f)] private float sparkPointSpacing = 0.1f;
        
        [Tooltip("전체 감지 간격(초)입니다. 0이면 매 프레임 검사합니다.")]
        [SerializeField, Min(0f)] private float detectionInterval = 0.05f;
        [Tooltip("동일 콜라이더를 다시 감지할 수 있는 간격(초)입니다.")]
        [FormerlySerializedAs("sameColliderCooldown")]
        [SerializeField, Min(0f)] private float sameColliderInterval = 0.2f;

        [Header("피격 테스트")]
        [SerializeField] private ActorSubStatSO targetStatDefinition;

        [SerializeField] private Volume cameraEffectPp;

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
        private readonly HashSet<(Collider collider, Vector3Int cell)> _detectedPoints = new();
        private readonly Dictionary<Collider, float> _colliderCooldowns = new();
        private RaycastHit[] _castHits = new RaycastHit[16];
        private Collider[] _overlaps = new Collider[16];
        private bool _attacking;
        private Collider _sampledCollider;
        private BladeFrame _lastObservedFrame;
        private bool _hasObservedFrame;
        private float _nextDetectionTime;
        
        public IReadOnlyList<BladeFrame> Trajectory => _trajectory.AsReadOnly();

        public Collider SourceCollider
        {
            get => sourceCollider;
            set
            {
                if (sourceCollider != value)
                    SetSourceCollider(value);
            }
        }

        // 무기 교체 시 해당 무기의 마커도 전달합니다. 캡슐 콜라이더는 생략할 수 있습니다.
        public void SetSourceCollider(Collider collider, Transform start = null, Transform end = null)
        {
            sourceCollider = collider;
            bladeStart = start;
            bladeEnd = end;
            SetSourceColliderEnabled(false);
            ResetTrajectory();
        }

        private bool HasValidSource => sourceCollider != null &&
            (sourceCollider is CapsuleCollider || (bladeStart != null && bladeEnd != null));

        private void ResetTrajectory()
        {
            _attacking = false;
            _trajectory.Clear();
            _detectedPoints.Clear();
            _sampledCollider = sourceCollider;
            _hasObservedFrame = false;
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
                // 긴 축은 검 길이로 보고, 나머지 두 축 중 큰 값을 OverlapSphere 반경으로 사용합니다.
                return Mathf.Max(Middle(size.x, size.y, size.z) * 0.5f, 0.001f);
            }
        }

        private static Vector3 Abs(Vector3 value) => new(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));

        private static float Middle(float a, float b, float c)
        {
            return a + b + c - Mathf.Min(a, b, c) - Mathf.Max(a, b, c);
        }

        private void SetSourceColliderEnabled(bool toggle)
        {
            if (sourceCollider == null || sourceCollider.enabled == toggle)
                return;

            sourceCollider.enabled = toggle;
            // 같은 프레임에 수행하는 SphereCast/OverlapSphere와 물리 충돌에 즉시 반영합니다.
            Physics.SyncTransforms();
        }

        private void Awake()
        {
            if (sourceCollider != null && !HasValidSource)
            {
                Debug.LogError("SparkTest: Source Collider를 지정하세요. CapsuleCollider 외에는 Blade Start / Blade End도 필요합니다.", this);
            }
            SetSourceColliderEnabled(false);
            ResetTrajectory();
        }

        private void Start()
        {
            if (sourceCollider == null)
            {
                Transform weapons = transform.Find("Weapons");
                if (weapons != null)
                    SetSourceCollider(weapons.GetComponentInChildren<Collider>(true), bladeStart, bladeEnd);
            }
        }

        private void LateUpdate()
        {
            // 인스펙터에서 런타임 참조를 교체한 경우에도 이전 궤적을 연결하지 않습니다.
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
                // 판정 종료가 관측된 현재 자세도 마지막 궤적으로 검사합니다.
                CaptureFrame();
                _attacking = false;
            }
            _lastObservedFrame = ReadBladeFrame();
            _hasObservedFrame = true;
        }

        // 애니메이션 이벤트에서 기존 콜라이더 활성화 대신 호출할 수 있습니다.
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

        private void StartRecording(bool includePreviousFrame = false)
        {
            _trajectory.Clear();
            _detectedPoints.Clear();
            _attacking = true;
            // 직접 콜라이더를 켰을 때 첫 LateUpdate까지 지나간 경로도 검사합니다.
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
                // 검사 구의 반지름까지 포함한 전체 길이를 실제 캡슐 높이에 맞춥니다.
                float halfSegment = Mathf.Max(0f, capsule.height * axialScale * 0.5f - radius);
                Vector3 offset = direction * halfSegment;
                return new BladeFrame(center - offset, center + offset, radius);
            }
            return new BladeFrame(bladeStart.position, bladeEnd.position, SweepRadius);
        }

        private void CaptureFrame()
        {
            BladeFrame current = ReadBladeFrame();
            BladeFrame previous = _trajectory.Count > 0 ? _trajectory[^1] : current;
            _trajectory.Add(current);
            if (Time.time < _nextDetectionTime)
                return;

            _nextDetectionTime = Time.time + Mathf.Max(0f, detectionInterval);
            _detectedPoints.Clear();

            // 애니메이션으로 움직인 대상 콜라이더 위치를 물리 쿼리에 반영합니다.
            Physics.SyncTransforms();
            DetectFrame(previous, current);
        }

        private void DetectFrame(BladeFrame previous, BladeFrame current)
        {
            float length = Mathf.Max(Vector3.Distance(previous.Start, previous.End),
                Vector3.Distance(current.Start, current.End));
            // 공간 샘플 간격은 검 두께로 자동 결정하고 시간 간격과 분리합니다.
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
                Vector3 previousBlade = previous.End - previous.Start;
                Vector3 currentBlade = current.End - current.Start;
                Vector3 blade = Vector3.Slerp(previousBlade, currentBlade, progress);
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

                // SphereCast 법선 대신 실제 콜라이더 표면의 법선을 구합니다.
                float travel = Mathf.Clamp(_castHits[i].distance, 0f, distance);
                Vector3 origin = from + delta / distance * travel;
                
                if (TryGetSurface(other, origin, -delta.normalized, out RaycastHit surface))
                    DoAttack(other, surface);
                else
                    DoAttack(other, _castHits[i]);
            }
        }

        private void CheckOverlap(Vector3 origin)
        {
            int count;
            while (true)
            {
                count = Physics.OverlapSphereNonAlloc(origin, SweepRadius, _overlaps, hitLayers, triggerInteraction);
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
                    DoAttack(other, surface);
            }
        }

        private bool CanHit(Collider other)
        {
            return other != null && other != sourceCollider &&
                !other.transform.IsChildOf(transform.root) &&
                (!_colliderCooldowns.TryGetValue(other, out float nextTime) || Time.time >= nextTime) &&
                other.CompareTag(hitTag);
        }

        private bool TryGetSurface(Collider other, Vector3 origin, Vector3 fallback, out RaycastHit hit)
        {
            Vector3 normal = origin - other.ClosestPointOnBounds(origin);
            float reach = Vector3.Distance(origin, other.bounds.center) + other.bounds.extents.magnitude + 1f;
            if (normal.sqrMagnitude < 0.000001f)
            {
                // 겹친 내부 지점은 한 방향만 검사하면 반대편 표면을 선택할 수 있습니다.
                // 여섯 방향에서 실제 표면을 찾아 검에 가장 가까운 면을 선택합니다.
                hit = default;
                float nearest = float.PositiveInfinity;
                for (int axis = 0; axis < 6; axis++)
                {
                    Vector3 direction = axis < 2 ? Vector3.right : axis < 4 ? Vector3.up : Vector3.forward;
                    if ((axis & 1) != 0)
                        direction = -direction;
                    if (!other.Raycast(new Ray(origin + direction * reach, -direction), out RaycastHit candidate, reach * 2f))
                        continue;
                    float distance = (candidate.point - origin).sqrMagnitude;
                    if (distance < nearest)
                    {
                        nearest = distance;
                        hit = candidate;
                    }
                }
                
                Debug.Log(!float.IsPositiveInfinity(nearest));
                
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

        private void DoAttack(Collider other, RaycastHit hit)
        {
            if (_colliderCooldowns.TryGetValue(other, out float nextTime) && Time.time < nextTime)
                return;
            
            var statModule = other.GetComponentInChildren<ActorStatModule>();
            if (statModule != null)
            {
                statModule.TryGetSubStat(targetStatDefinition, out ActorSubStatSO targetStat);
                targetStat.ChangeCurrentValue(-10);
                Debug.Log($"{targetStat.CurrentValue} / {targetStat.MaxValue}");

                other.TryGetComponent(out CinemachineCollisionImpulseSource impulseSource);
                impulseSource.GenerateImpulse();

                cameraEffectPp.profile.TryGet<ChromaticAberration>(out var cA);
                LMotion.Create(1f, cA.intensity.value, 0.2f)
                    .WithEase(Ease.OutQuad)
                    .Bind(x => cA.intensity.value = x);

                LMotion.Create(0.1f, 1f, 0.2f)
                    .WithEase(Ease.OutQuad)
                    .Bind(x => Time.timeScale = x);

                other.TryGetComponent(out DismemberTest dm);
                if (dm != null)
                    dm.DoDismember();
            }

            // 피격 콜라이더가 자식에 있어도 Actor 루트의 피드백을 찾습니다.
            other.GetComponentInParent<HitEmissionFeedback>()?.PlayHit(hit);

            // 이번 감지 안에서 같은 접촉 영역만 합칩니다.
            float spacing = Mathf.Max(sparkPointSpacing, 0.01f);
            Vector3Int cell = Vector3Int.FloorToInt(hit.point / spacing);
            if (!_detectedPoints.Add((other, cell)))
                return;

            Vector3 up = Mathf.Abs(Vector3.Dot(hit.normal, Vector3.up)) > 0.99f
                ? Vector3.forward : Vector3.up;
            PoolableVfx spark = poolManager.Pop<PoolableVfx>(sparkParticle);
            foreach (ParticleSystem particle in spark.GetComponentsInChildren<ParticleSystem>(true))
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            spark.PlayVfx(hit.point + hit.normal * surfaceOffset, Quaternion.LookRotation(hit.normal, up));
            // 첫 생성 즉시 쿨타임을 시작해 같은 검사 안의 후속 접촉점도 제한합니다.
            _colliderCooldowns[other] = Time.time + Mathf.Max(0f, sameColliderInterval);
            // 검이 비활성화되어도 풀 반환이 중단되지 않도록 VFX에서 실행합니다.
            spark.StartCoroutine(Push(spark));
        }

        private IEnumerator Push(PoolableVfx poolable)
        {
            yield return new WaitForSeconds(poolable.PlayableVfx.VfxDuration);
            poolManager.Push(poolable);
        }

        private void OnDisable()
        {
            _attacking = false;
            _hasObservedFrame = false;
            _colliderCooldowns.Clear();
            _detectedPoints.Clear();
            _nextDetectionTime = 0f;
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
                if (i > 0)
                {
                    Gizmos.DrawLine(_trajectory[i - 1].Start, frame.Start);
                    Gizmos.DrawLine(_trajectory[i - 1].End, frame.End);
                }
            }
        }
    }
}
