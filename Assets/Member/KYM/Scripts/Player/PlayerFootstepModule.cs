using System;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.MapSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    [Serializable]
    public enum Foots
    {
        LeftFoot = 0,
        RightFoot = 1
    }
    public class PlayerFootstepModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private Transform leftFoot;
        [SerializeField] private Transform rightFoot;
        [SerializeField] private LayerMask groundLayer;

        [Header("바닥 검사 관련")]
        [SerializeField] private float rayStartHeight;
        [SerializeField] private float rayDistance;

        [Header("이펙트 관련")]
        [SerializeField] private GameEventChannelSO createChannel;
        

        private PlayerController _player;
        private PlayerAnimateTrigger _playerTrigger;

        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            Debug.Assert(_player != null, "PlayerFootstepModule은 플레이어 전용입니다.");
            
            _playerTrigger = _player.GetModule<PlayerAnimateTrigger>();
        }
        
        public void AfterInit()
        {
            _playerTrigger.OnFootstep += SpawnFootStepEffect;
        }

        private void OnDestroy()
        {
            _playerTrigger.OnFootstep -= SpawnFootStepEffect;
        }

        public void SpawnFootStepEffect(Foots foot)
        {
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
                            effect, hit.point + hit.normal * 0.02f, rotation));
        }
        
    }
}