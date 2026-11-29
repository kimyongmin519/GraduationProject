using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerControlModule : MonoBehaviour, IModule
    {
        [SerializeField] private GameEventChannelSO playerChannel;
        private PlayerController _player;
        private IControlMovement _movement;
        private AbstractSkillModule _skills;

        public bool IsLocked { get; private set; }

        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            _movement = owner.GetModule<IControlMovement>();
            _skills = owner.GetModule<AbstractSkillModule>();
        }

        private void OnEnable()
        {
            if (playerChannel != null)
                playerChannel.AddListener<PlayerControlLockEvent>(HandleControlLock);
        }

        private void OnDisable()
        {
            if (playerChannel != null)
                playerChannel.RemoveListener<PlayerControlLockEvent>(HandleControlLock);
        }

        private void HandleControlLock(PlayerControlLockEvent evt)
        {
            if (_player == null || evt.Player != _player) return;

            if (evt.Locked) LockControl();
            else UnlockControl();
        }

        private void LockControl()
        {
            if (IsLocked) return;
            IsLocked = true;
            _skills.StopSkillIfNotFinished();
            _movement.CanManualMove = false;
            _movement.SetMovementDirection(Vector2.zero);
            _movement.SetMovementVelocity(Vector3.zero);
            _player.PlayerInput.SetPlayerControl(false, allowInteraction: false);
        }

        private void UnlockControl()
        {
            if (!IsLocked) return;
            IsLocked = false;
            if (_player.IsDead) return;
            _movement.CanManualMove = true;
            _player.PlayerInput.SetPlayerControl(true);
        }
    }
}
