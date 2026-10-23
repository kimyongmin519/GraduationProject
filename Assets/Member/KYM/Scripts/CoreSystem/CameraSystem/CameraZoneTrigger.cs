using Member.KYM.Scripts.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class CameraZoneTrigger : MonoBehaviour
    {
        [Header("이 구역에서 사용할 카메라")]
        [SerializeField] private CinemachineCamera targetCamera;
        [SerializeField] private int activePriority = 10;

        private static CameraZoneTrigger _activeZone;
        private PrioritySettings _previousPriority;
        private bool _previousEnabled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetActiveZone() => _activeZone = null;

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            Debug.Assert(targetCamera != null, "구역에서 사용할 시네머신 카메라를 연결해야 합니다.", this);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isActiveAndEnabled) return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || player.IsDead || _activeZone == this) return;

            // 마지막으로 진입한 구역만 일반 구역 카메라의 우선순위를 높인다.
            if (_activeZone != null) _activeZone.RestoreCamera();

            _previousPriority = targetCamera.Priority;
            _previousEnabled = targetCamera.enabled;
            targetCamera.Follow = player.transform;
            targetCamera.Priority = activePriority;
            targetCamera.enabled = true;
            _activeZone = this;
        }

        private void RestoreCamera()
        {
            targetCamera.Priority = _previousPriority;
            targetCamera.enabled = _previousEnabled;
        }

        private void OnDisable()
        {
            if (_activeZone != this) return;

            RestoreCamera();
            _activeZone = null;
        }

        // 트리거를 빠져나가도 선택을 유지하며, 다음 구역 진입 시 교체한다.
    }
}
