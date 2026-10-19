using System;
using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Serialization;
using Vector3 = UnityEngine.Vector3;

namespace Member.KYM.Scripts.CoreSystem.EffectSystem
{
    public class WeaponTrail : MonoBehaviour, IModule, IAfterInitModule //최적화를 위해 나중에 수정해야함
    {
        private struct TrailSample
        {
            public Vector3 Start;
            public Vector3 End;
            public float CreatedTime;
        }
        

        [SerializeField, Min(0f)] private float trailLifetime = 0.15f;
        [SerializeField] private Transform trailStart;
        [SerializeField] private Transform trailEnd;

        [Header("메시 관련")]
        [SerializeField] private MeshFilter trailMeshFilter;
        [SerializeField] private float sampleAddInterval;
        private double _lastSampleAddTime;

        private readonly List<TrailSample> _samples = new();
        private Mesh _trailMesh;
        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();
        private readonly List<Vector2> _uvs = new();

        private bool _isEmitting = false;
        
        //모듈 관련
        private ModuleOwner _owner;
        private AnimationTrailTrigger trailTrigger;
        private AgentTrigger agentTrigger;
        private ISkillModule _skillModule;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;   
        }
        
        public void AfterInit()
        {
            _trailMesh = new Mesh();
            _trailMesh.name = "Weapon Trail";
            _trailMesh.MarkDynamic();
            
            trailMeshFilter.sharedMesh = _trailMesh;
            
            trailTrigger = _owner.GetModule<AnimationTrailTrigger>();
            Debug.Assert(trailTrigger != null, "WeaponTrail은 trailTrigger가 필요합니다!");
            agentTrigger = _owner.GetModule<AgentTrigger>();
            _skillModule = _owner.GetModule<ISkillModule>();
            Debug.Assert(_skillModule != null, "WeaponTrail은 ISkillModule이 필요합니다!");
            
            trailTrigger.OnTrailStart += StartTrail;
            trailTrigger.OnTrailEnd += StopTrail;
            agentTrigger.OnAnimationEnd += StopTrail;
            _skillModule.OnCurrentSkillEnd += StopTrail;

            _lastSampleAddTime = Time.time;
        }

        private void OnDestroy()
        {
            trailTrigger.OnTrailStart -= StartTrail;
            trailTrigger.OnTrailEnd -= StopTrail;
            agentTrigger.OnAnimationEnd -= StopTrail;
            _skillModule.OnCurrentSkillEnd -= StopTrail;
            
            Destroy(_trailMesh);
        }

        private void LateUpdate()
        {
            if (_lastSampleAddTime + sampleAddInterval < Time.time)
            {
                SetMeshInformation();
                RebuildMesh();
                
                _lastSampleAddTime = Time.time;
            }
        }
        
        public void StartTrail()
        {
            _samples.Clear();
            _trailMesh.Clear();
            _isEmitting = true;
        }

        public void StopTrail()
        {
            _isEmitting = false;
        }


        private void SetMeshInformation()
        {
            Vector3 currentStart = trailStart.position;
            Vector3 currentEnd = trailEnd.position;

            float currentTime = Time.time;

            if (_isEmitting)
            {
                _samples.Add(new TrailSample
                {
                    Start = currentStart,
                    End = currentEnd,
                    CreatedTime = currentTime,
                });
            }

            while (_samples.Count > 0
                   && currentTime - _samples[0].CreatedTime > trailLifetime)
            {
                _samples.RemoveAt(0); //가장 오래된 샘플을 지운다.
            }
        }

        private void RebuildMesh()
        {
            _trailMesh.Clear();
            _vertices.Clear();
            _triangles.Clear();
            _uvs.Clear();

            if (_samples.Count < 2) return;
            
            Transform meshTransform = trailMeshFilter.transform;

            for (int i = 0; i < _samples.Count; i++)
            {
                TrailSample sample = _samples[i];
                
                Vector3 center = (sample.Start + sample.End) * 0.5f;

                
                float u = (float)i / (_samples.Count - 1); //그리는 샘플 범위를 정규화 (uv를 씌우기 위해)
                _uvs.Add(new Vector2(u, 0f));
                _uvs.Add(new Vector2(u, 1f));
                
                Vector3 start = Vector3.Lerp(center, sample.Start, u);
                Vector3 end = Vector3.Lerp(center, sample.End, u);

                _vertices.Add(meshTransform.InverseTransformPoint(start));
                _vertices.Add(meshTransform.InverseTransformPoint(end));
                
                if (i == 0) continue; //그리기 시작한거면 넘어가기

                int index = (i - 1) * 2;
                
                _triangles.Add(index);
                _triangles.Add(index + 1);
                _triangles.Add(index + 2);
                
                _triangles.Add(index + 2);
                _triangles.Add(index + 1);
                _triangles.Add(index + 3);
            }

            _trailMesh.SetVertices(_vertices);
            _trailMesh.SetUVs(0, _uvs);
            _trailMesh.SetTriangles(_triangles, 0); //머티리얼 하나만 사용하니 서브메시는 0
            //그동안 세팅한 정점과 트라이앵글, uv을 메시에 세팅해준다.
        }

        private void OnDrawGizmosSelected()
        {
            if (trailStart == null || trailEnd == null) return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(trailStart.position, trailEnd.position);
        }
    }
}
