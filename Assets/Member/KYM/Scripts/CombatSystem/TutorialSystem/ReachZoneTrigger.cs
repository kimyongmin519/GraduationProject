using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.Events.TutorialEvents;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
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
        private ITransparencyFade _markerFade;
        private PlayerController _insidePlayer;
        public bool ContainsPlayer(PlayerController player) => _insidePlayer == player && _playerColliders.Count > 0;

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
            if (destinationMarker != null)
            {
                _markerFade = destinationMarker.GetComponent<ITransparencyFade>();
                _markerFade.SetOpacityImmediate(0f);
                destinationMarker.SetActive(false);
            }
        }

        private void OnEnable() => tutorialChannel.AddListener<SetTutorialPathGuideEvent>(HandlePathGuide);

        private void HandlePathGuide(SetTutorialPathGuideEvent evt)
        {
            if (evt.Location != locationName) return;
            if (destinationMarker == null) return;

            if (evt.Visible)
            {
                destinationMarker.SetActive(true);
                _markerFade.FadeTo(1f);
            }
            else if (destinationMarker.activeSelf)
            {
                _markerFade.FadeTo(0f, () => destinationMarker.SetActive(false));
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            bool firstCollider = _playerColliders.Count == 0;
            if (!_playerColliders.Add(other) || !firstCollider) return;
            _insidePlayer = player;
            tutorialChannel.RaiseEvent(TutorialGameEvents.LocationReached.InitData(player, locationName));
        }

        private void OnTriggerExit(Collider other)
        {
            _playerColliders.Remove(other);
            if (_playerColliders.Count == 0) _insidePlayer = null;
        }

        private void OnDisable()
        {
            tutorialChannel.RemoveListener<SetTutorialPathGuideEvent>(HandlePathGuide);
            if (destinationMarker != null)
            {
                if (_markerFade != null) _markerFade.SetOpacityImmediate(0f);
                destinationMarker.SetActive(false);
            }
            _playerColliders.Clear();
            _insidePlayer = null;
        }
    }
}
