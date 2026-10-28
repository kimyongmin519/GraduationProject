
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [RequireComponent(typeof(BoxCollider))]
    public class ReachZoneStep : TutorialStep
    {
        [SerializeField] private GameObject pointVisual; //목표 지점 껐다 켜줄꺼

        private bool _isRunning;

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        public override void Begin()
        {
            _isRunning = true;
            pointVisual.SetActive(true);
        }

        public override void End()
        {
            _isRunning = false;
            pointVisual.SetActive(false);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!_isRunning) return;

            PlayerController player = other.GetComponentInParent<PlayerController>();

            if (player == null) return;

            Complete();
        }
    }
}