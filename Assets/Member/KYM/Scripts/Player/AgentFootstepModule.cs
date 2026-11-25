using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.ObjectPool.Runtime;
using GGMLib.SoundSystem;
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

        [Header("발자국 사운드")]
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private FootstepSoundProfileSO soundProfile;

        [Header("블렌드 트리 이벤트 중복 방지용")]
        [SerializeField, Min(0f)] private float duplicateEventInterval = 0.15f;

        private readonly Queue<(Foots Foot, float Time)> _recentFootsteps = new(8);
        private readonly Dictionary<Collider, (GroundSurface Surface, WaterRippleSurface Water)> _surfaceCache = new();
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
            
            if (!_surfaceCache.TryGetValue(hit.collider, out var ground))
            {
                ground = (hit.collider.GetComponent<GroundSurface>(), hit.collider.GetComponent<WaterRippleSurface>());
                _surfaceCache.Add(hit.collider, ground);
            }

            if (ground.Water != null)
                ground.Water.AddRipple(hit.point);
            
            GroundSurface surface = ground.Surface;
            
            if (surface == null || surface.SurfaceData == null) return;

            PoolItemSO effect = surface.SurfaceData.FootstepEffect;
            if (effect != null)
            {
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                createChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                    effect, hit.point + hit.normal * 0.02f, rotation, footEffectScale));
            }

            SoundClipSO sound = soundProfile != null
                ? soundProfile.GetSound(surface.SurfaceData.SurfaceType)
                : null;
            if (sound == null)
                sound = surface.SurfaceData.FootstepSound;
            if (sound != null)
                soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(hit.point, sound));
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
            _surfaceCache.Clear();
        }
        
    }
}
