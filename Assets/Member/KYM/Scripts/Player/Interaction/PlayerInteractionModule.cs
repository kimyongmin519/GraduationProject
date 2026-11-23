using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Interaction
{
    public class PlayerInteractionModule : MonoBehaviour, IModule
    {
        private PlayerController _player;
        private PlayerControlModule _controlModule;
        private PlayerRespawnModule _respawnModule;
        private bool _interactionCommited;

        private IAnimatedInteractable _target;
        public IAnimatedInteractable Target
        {
            get => _target;
            private set
            {
                if (_target == value) return;

                _target = value;
                OnInteractionStateChanged?.Invoke();
            }
        } 
        public bool IsInteracting => Target != null;
        public bool IsRespawnStand { get; private set; }

        public event Action OnInteractionStateChanged;

        public void RefreshInteractionState() => OnInteractionStateChanged?.Invoke();
        
        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            _controlModule = owner.GetModule<PlayerControlModule>();
            Debug.Assert(_controlModule != null, "플레이어 인터랙션 모듈은 컨트롤 모듈이 필요합니다.");
            _respawnModule = owner.GetModule<PlayerRespawnModule>();
            Debug.Assert(_respawnModule != null, "플레이어 인터랙션 모듈은 리스폰 모듈이 필요합니다.");
        }

        public bool TryBeginInteraction(IAnimatedInteractable target)
        {
            if (target == null || IsInteracting || _player.IsDead
                || !_player.IsLocomotionState || _controlModule.IsLocked)
                return false;
            
            if (!target.CanInteract())
                return false;

            if (target is Bonfire { IsLit: true } bonfire)
            {
                PlayerRenderer renderer = _player.GetModule<PlayerRenderer>();
                if (!renderer.HasWeaponAnimation(bonfire.SitAnimParam) || !renderer.HasWeaponAnimation(bonfire.StandAnimParam))
                {
                    Debug.LogWarning("화톳불의 앉기와 일어서기 애니메이션을 연결해야 합니다.", bonfire);
                    return false;
                }

                Target = bonfire;
                _player.ChangeState(PlayerState.REST, 0.25f);
                return true;
            }

            Target = target;
            _player.ChangeState(PlayerState.INTERACT, 0.25f);
            return true;
        }

        public void CommitInInteraction()
        {
            if (Target == null || _interactionCommited || !Target.CanInteract())
                return;

            _interactionCommited = true;

            if (Target is Bonfire bonfire)
            {
                if (bonfire.TryLight())
                    SaveCheckpoint(bonfire);

                return;
            }

            Target.Interact();
        }

        public void BeginRespawnStand(Bonfire bonfire)
        {
            Target = bonfire;
            IsRespawnStand = true;
            _player.ChangeState(PlayerState.REST, 0f);
        }

        public void SaveCheckpoint(Bonfire bonfire)
        {
            if (bonfire.RespawnPoint != null)
                _respawnModule?.SetCheckpoint(bonfire.CheckpointId, bonfire.RespawnPoint);
        }

        public void ClearInteraction()
        {
            Target = null;
            _interactionCommited = false;
            IsRespawnStand = false;
        }
    }
}
