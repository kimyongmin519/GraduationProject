using System;
using UnityEngine;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using System.Collections.Generic;
using UnityEngine.AI;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [RequireComponent(typeof(LineRenderer))]
    [RequireComponent(typeof(RendererOpacityFade))]
    public class TutorialPathGuide : MonoBehaviour
    {
        [SerializeField] private Transform source;
        [SerializeField] private Transform target;

        [Tooltip("0이면 매 프레임 갱신")]
        [SerializeField, Min(0f)] private float refreshInterval = 0.05f;
        [SerializeField, Min(0.01f)] private float sampleDistance = 2f;
        [SerializeField] private float heightOffset = 0.05f;
        [SerializeField, Min(0.05f)] private float pointSpacing = 0.3f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField, Min(0.01f)] private float groundProbeHeight = 0.5f;

        private readonly List<Vector3> _linePoints = new();

        private LineRenderer _lineRenderer;
        private NavMeshPath _path; //길 찾는데 쓸 패쓰 객체
        private float _nextRefreshTime;
        private Vector3[] _pathCorners = Array.Empty<Vector3>();
        private ITransparencyFade _fade;
        private bool _isHiding;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.enabled = false;
            _fade = GetComponent<ITransparencyFade>();
            _fade.SetOpacityImmediate(0f);
            
            _path = new NavMeshPath();
        }

        private void Update()
        {
            if (_isHiding) return;

            if (source == null || target == null)
            {
                _lineRenderer.enabled = false;
                return;
            }

            if (Time.time < _nextRefreshTime) return;
            
            _nextRefreshTime = Time.time + refreshInterval;
            RefreshPath();
        }

        private void RefreshPath()
        {
            bool hasStart = NavMesh.SamplePosition(source.position, out NavMeshHit start,
                sampleDistance, NavMesh.AllAreas);
            
            bool hasEnd = NavMesh.SamplePosition(target.position, out NavMeshHit end,
                sampleDistance, NavMesh.AllAreas);

            if (!hasEnd)
            {
                _lineRenderer.enabled = false;
                return;
            }

            if (!hasStart)
            {
                // NavMesh에서 떨어져도 같은 목적지의 마지막 경로를 사용한다.
                DrawPath(_pathCorners);
                return;
            }

            bool found = NavMesh.CalculatePath(
                start.position, end.position, NavMesh.AllAreas, _path);
            
            if (!found || _path.status != NavMeshPathStatus.PathComplete)
            {
                _lineRenderer.enabled = false;
                return;
            }
            
            _pathCorners = _path.corners;
            DrawPath(_pathCorners);
        }

        private void DrawPath(Vector3[] corners)
        {
            _linePoints.Clear();

            if (corners.Length < 2)
            {
                _lineRenderer.enabled = false;
                return;
            }

            int firstSegment = FindClosestSegment(corners, out Vector3 firstPoint);
            for (int i = firstSegment; i < corners.Length - 1; i++)
            {
                Vector3 start = i == firstSegment ? firstPoint : corners[i];
                Vector3 end = corners[i + 1];
                Vector3 delta = end - start;
                bool followGround = Mathf.Abs(delta.y) <= new Vector2(delta.x, delta.z).magnitude;
                float distance = Vector3.Distance(start, end);
                int segments = Mathf.Max(1, Mathf.CeilToInt(distance / pointSpacing));

                for (int j = 0; j < segments; j++)
                {
                    float progress = (float)j / segments;
                    Vector3 point = Vector3.Lerp(start, end, progress);
                    _linePoints.Add(followGround ? GetGroundPoint(point) : point + Vector3.up * heightOffset);
                }
            }

            _linePoints.Add(GetGroundPoint(corners[corners.Length - 1]));
            _lineRenderer.positionCount = _linePoints.Count;
            _lineRenderer.SetPositions(_linePoints.ToArray());
            _lineRenderer.enabled = true;
        }

        private int FindClosestSegment(Vector3[] corners, out Vector3 closestPoint)
        {
            int index = 0;
            float closestDistance = float.PositiveInfinity;
            closestPoint = corners[0];
            for (int i = 0; i < corners.Length - 1; i++)
            {
                Vector3 delta = corners[i + 1] - corners[i];
                float progress = delta.sqrMagnitude > 0f
                    ? Mathf.Clamp01(Vector3.Dot(source.position - corners[i], delta) / delta.sqrMagnitude)
                    : 0f;
                Vector3 point = corners[i] + delta * progress;
                float distance = (source.position - point).sqrMagnitude;
                if (distance >= closestDistance) continue;

                closestDistance = distance;
                closestPoint = point;
                index = i;
            }
            return index;
        }

        private Vector3 GetGroundPoint(Vector3 point)
        {
            Vector3 origin = point + Vector3.up * groundProbeHeight;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                groundProbeHeight * 2f, groundLayer, QueryTriggerInteraction.Ignore))
            {
                return hit.point + Vector3.up * heightOffset;
            }

            return point + Vector3.up * heightOffset;
        }
        
        public void Show(Transform start, Transform destination)
        {
            if (target != null)
            {
                _isHiding = true;
                _fade.FadeTo(0f, () => BeginShow(start, destination));
                return;
            }

            BeginShow(start, destination);
        }

        private void BeginShow(Transform start, Transform destination)
        {
            _isHiding = false;
            _pathCorners = Array.Empty<Vector3>();
            source = start;
            target = destination;
            _fade.SetOpacityImmediate(0f);
            RefreshPath();
            _nextRefreshTime = Time.time + refreshInterval;
            _fade.FadeTo(1f);
        }

        public void Hide()
        {
            _isHiding = true;
            _fade.FadeTo(0f, FinishHide);
        }

        public void HideImmediate()
        {
            _fade.SetOpacityImmediate(0f);
            FinishHide();
        }

        private void FinishHide()
        {
            _isHiding = false;
            _pathCorners = Array.Empty<Vector3>();
            target = null;
            _lineRenderer.enabled = false;
        }

        private void OnDisable()
        {
            if (_lineRenderer != null) HideImmediate();
        }
    }
}
