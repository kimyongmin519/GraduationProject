using System;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [RequireComponent(typeof(LineRenderer))]
    public class TutorialPathGuide : MonoBehaviour
    {
        [SerializeField] private Transform source;
        [SerializeField] private Transform target;

        [SerializeField, Min(0.01f)] private float refreshInterval = 0.3f;
        [SerializeField, Min(0.01f)] private float sampleDistance = 2f;
        [SerializeField] private float heightOffset = 0.05f;

        private LineRenderer _lineRenderer;
        private NavMeshPath _path; //길 찾는데 쓸 패쓰 객체
        private float _nextRefreshTime;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.enabled = false;
            
            _path = new NavMeshPath();
        }

        private void Update()
        {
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

            if (!hasStart || !hasEnd)
            {
                _lineRenderer.enabled = false;
                return;
            }

            bool found = NavMesh.CalculatePath(
                start.position, end.position, NavMesh.AllAreas, _path);
            
            if (!found || _path.status != NavMeshPathStatus.PathComplete)
            {
                _lineRenderer.enabled = false;
                return;
            }
            
            Vector3[] points = _path.corners;

            for (int i = 0; i < points.Length; i++)
                points[i] += Vector3.up * heightOffset;

            _lineRenderer.positionCount = points.Length;
            _lineRenderer.SetPositions(points);
            _lineRenderer.enabled = true;
        }
        
        public void Show(Transform start, Transform destination)
        {
            source = start;
            target = destination;
            _nextRefreshTime = 0f;
        }

        public void Hide()
        {
            target = null;
            _lineRenderer.enabled = false;
        }

        private void OnDisable()
        {
            _lineRenderer.enabled = false;
        }
    }
}