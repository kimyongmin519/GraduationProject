using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.Events.TutorialEvents;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialPathGuideController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO tutorialChannel;
        [SerializeField] private TutorialPathGuide pathGuide;

        private ReachZoneTrigger[] _zones;
        private AssetNameSO _currentLocation;

        private void Awake()
        {
            _zones = FindObjectsByType<ReachZoneTrigger>(FindObjectsInactive.Include);
        }

        private void OnEnable()
        {
            tutorialChannel.AddListener<SetTutorialPathGuideEvent>(HandlePathGuide);
        }

        private void OnDisable()
        {
            tutorialChannel.RemoveListener<SetTutorialPathGuideEvent>(HandlePathGuide);
            pathGuide.HideImmediate();
            _currentLocation = null;
        }

        private void HandlePathGuide(SetTutorialPathGuideEvent evt)
        {
            if (!evt.Visible)
            {
                if (_currentLocation == evt.Location)
                {
                    pathGuide.Hide();
                    _currentLocation = null;
                }
                return;
            }

            pathGuide.Hide();
            _currentLocation = null;

            foreach (ReachZoneTrigger zone in _zones)
            {
                if (zone.LocationName != evt.Location) continue;

                _currentLocation = evt.Location;
                pathGuide.Show(evt.Player.transform, zone.GuidePoint);
                return;
            }
        }
    }
}
