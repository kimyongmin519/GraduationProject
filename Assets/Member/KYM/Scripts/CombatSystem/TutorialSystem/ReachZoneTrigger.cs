using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [RequireComponent(typeof(BoxCollider))]
    public class ReachZoneTrigger : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO gameplayChannel;
        [SerializeField] private AssetNameSO location;

        private readonly HashSet<Collider> _playerColliders = new();

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            bool firstCollider = _playerColliders.Count == 0;
            if (!_playerColliders.Add(other) || !firstCollider) return;

            gameplayChannel.RaiseEvent(new LocationReachedEvent(player, location));
        }

        private void OnTriggerExit(Collider other)
        {
            _playerColliders.Remove(other);
        }

        private void OnDisable()
        {
            _playerColliders.Clear();
        }
    }
}
