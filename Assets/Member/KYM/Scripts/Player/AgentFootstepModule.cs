using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.EnvironmentSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    [Serializable]
    public enum Foots
    {
        LeftFoot = 0,
        RightFoot = 1
    }
    public class AgentFootstepModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private Transform leftFoot;
        [SerializeField] private Transform rightFoot;
        [SerializeField] private LayerMask groundLayer;

        [Header("바닥 검사 관련")]
        [SerializeField] private float rayStartHeight;
        [SerializeField] private float rayDistance;

        [Header("이펙트 관련")]
        [SerializeField] private GameEventChannelSO createChannel;
        [Min(0f), SerializeField] private float footEffectScale = 1f;

        [Header("블렌드 트리 이벤트 중복 방지용")]
        [SerializeField, Min(0f)] private float duplicateEventInterval = 0.15f;

        private readonly Queue<(Foots Foot, float Time)> _recentFootsteps = new(8);
        private ModuleOwner _owner;
        private AgentTrigger _agentTrigger;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            
            _agentTrigger = _owner.GetModule<AgentTrigger>();
        }
        
        public void AfterInit()
        {
            _agentTrigger.OnFootstep += SpawnFootStepEffect;
        }

        private void OnDestroy()
        {
            _agentTrigger.OnFootstep -= SpawnFootStepEffect;
        }

        public void SpawnFootStepEffect(Foots foot)
        {
            if (!TryAcceptFootstep(foot)) return;

            Transform curFoot = foot == Foots.LeftFoot ? leftFoot : rightFoot;
            Vector3 origin = curFoot.position + (Vector3.up * rayStartHeight);

            if (!Physics.Raycast(origin, Vector3.down,
                    out RaycastHit hit, rayDistance, groundLayer))
                return;
            
            if (hit.collider.TryGetComponent(out WaterRippleSurface water))
            {
                water.AddRipple(hit.point);
            }
            
            GroundSurface surface = hit.collider.GetComponent<GroundSurface>();
            
            if (surface == null) return;

            PoolItemSO effect = surface.SurfaceData.FootstepEffect;
            if (effect == null) return;
            
            Quaternion rotation
                = Quaternion.FromToRotation(Vector3.up, hit.normal); //시작 방향을 목표 방향으로 돌리는 쿼터니언을 뽑는다.
            
            createChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                            effect, hit.point + hit.normal * 0.02f, rotation, footEffectScale));
        }

        private bool TryAcceptFootstep(Foots foot)
        {
            float currentTime = Time.time;

            while (_recentFootsteps.Count > 0
                   && currentTime - _recentFootsteps.Peek().Time >= duplicateEventInterval)
            {
                _recentFootsteps.Dequeue();
            }

            foreach (var recent in _recentFootsteps)
            {
                if (recent.Foot == foot) return false;
            }

            _recentFootsteps.Enqueue((foot, currentTime));
            return true;
        }

        private void OnDisable()
        {
            _recentFootsteps.Clear();
        }
        
    }
}
