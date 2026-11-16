using Member.KYM.Scripts.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(BossZone))]
    [DefaultExecutionOrder(-100)]
    public class BossZoneCameraController : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera combatCam;

        private BossZone _zone;
        private BoxCollider _bounds;
        private Transform _playerTarget;
        private Transform _followTarget;

        private void Awake()
        {
            _zone = GetComponent<BossZone>();
            _bounds = GetComponent<BoxCollider>();
            _followTarget = new GameObject("전투 카메라 추적 중심").transform;
            _followTarget.SetParent(transform, false);
            combatCam.Follow = _followTarget;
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
            _playerTarget = player.transform;
            UpdateFollowTarget();
            combatCam.PreviousStateIsValid = false;
            combatCam.enabled = true;
        }
        private void HandleExitCamera()
        {
            combatCam.enabled = false;
            _playerTarget = null;
        }

        private void LateUpdate()
        {
            if (_playerTarget != null) UpdateFollowTarget();
        }

        private void UpdateFollowTarget()
        {
            // 존이 회전하거나 크기가 바뀌어도 로컬 XZ 경계를 기준으로 제한한다.
            Vector3 position = _bounds.transform.InverseTransformPoint(_playerTarget.position);
            Vector3 min = _bounds.center - _bounds.size * 0.5f;
            Vector3 max = _bounds.center + _bounds.size * 0.5f;
            position.x = Mathf.Clamp(position.x, min.x, max.x);
            position.z = Mathf.Clamp(position.z, min.z, max.z);
            _followTarget.position = _bounds.transform.TransformPoint(position);
        }

        private void OnDestroy()
        {
            if (_followTarget != null) Destroy(_followTarget.gameObject);
        }

    }
}
