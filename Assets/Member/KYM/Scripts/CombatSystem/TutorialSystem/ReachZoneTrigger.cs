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
        [SerializeField] private GameObject destinationMarker;

        public AssetNameSO LocationName => locationName;
        public Transform GuidePoint => guidePoint;

        private readonly HashSet<Collider> _playerColliders = new();

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
            if (destinationMarker != null) destinationMarker.SetActive(false);
        }

        private void OnEnable() => tutorialChannel.AddListener<SetTutorialPathGuideEvent>(HandlePathGuide);

        private void HandlePathGuide(SetTutorialPathGuideEvent evt)
        {
            if (evt.Location != locationName) return;
            if (destinationMarker != null) destinationMarker.SetActive(evt.Visible);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            bool firstCollider = _playerColliders.Count == 0;
            if (!_playerColliders.Add(other) || !firstCollider) return;

            if (destinationMarker != null) destinationMarker.SetActive(false);
            tutorialChannel.RaiseEvent(TutorialGameEvents.LocationReached.InitData(player, locationName));
        }

        private void OnTriggerExit(Collider other)
        {
            _playerColliders.Remove(other);
        }

        private void OnDisable()
        {
            tutorialChannel.RemoveListener<SetTutorialPathGuideEvent>(HandlePathGuide);
            if (destinationMarker != null) destinationMarker.SetActive(false);
            _playerColliders.Clear();
        }
    }
}
