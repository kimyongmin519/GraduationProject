using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.Events.TutorialEvents;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [RequireComponent(typeof(BoxCollider))]
    public class ReachZoneTrigger : MonoBehaviour
    {
        [FormerlySerializedAs("gameplayChannel")]
        [SerializeField] private GameEventChannelSO tutorialChannel;
        [SerializeField] private AssetNameSO locationName;
        [SerializeField] private Transform guidePoint;

        public AssetNameSO LocationName => locationName;
        public Transform GuidePoint => guidePoint;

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

            tutorialChannel.RaiseEvent(TutorialGameEvents.LocationReached.InitData(player, locationName));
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
