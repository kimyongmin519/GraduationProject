using Member.KYM.Scripts.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(CombatZone))]
    public class CombatZoneCameraController : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera combatCam;

        private CombatZone _zone;

        private void Awake()
        {
            _zone = GetComponent<CombatZone>();
            combatCam.enabled = false;
        }

        private void OnEnable()
        {
            _zone.OnPlayerEnter += HandleEnterCamera;
            _zone.OnPlayerExit += HandleExitCamera;
        }
        
        private void OnDisable()
        {
            _zone.OnPlayerEnter -= HandleEnterCamera;
            _zone.OnPlayerExit -= HandleExitCamera;
            HandleExitCamera();
        }

        private void HandleEnterCamera(PlayerController player)
        {
            combatCam.Follow = player.transform;
            combatCam.enabled = true;
        }
        private void HandleExitCamera()
        {
            combatCam.enabled = false;
        }

    }
}