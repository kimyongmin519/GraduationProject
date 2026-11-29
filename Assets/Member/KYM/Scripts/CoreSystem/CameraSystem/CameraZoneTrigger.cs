using System.Collections.Generic;
using Member.KYM.Scripts.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem
{
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class CameraZoneTrigger : MonoBehaviour
    {
        [Header("자기 휘하 자식에 있는 콜라이더가 카메라의 전 범위가 되며 Trigger로 설정해야한다.")]
        [SerializeField] private CinemachineCamera targetCamera;
        [SerializeField] private int activePriority = 10;
        [Tooltip("이 시간 동안 구역에 머물렀을 때 전환합니다. 경계에서 짧게 드나드는 전환을 줄입니다.")]
        [SerializeField, Min(0f)] private float activationDelay = 0.15f;

        private static CameraZoneTrigger _activeZone;
        private static readonly List<CameraZoneTrigger> OccupiedZones = new();
        private BoxCollider[] _zoneColliders;
        private CharacterController _playerCollider;
        private PlayerController _occupant;
        private float _activationTime;
        private PrioritySettings _previousPriority;
        private bool _previousEnabled;

        private void Awake()
        {
            _zoneColliders = GetComponentsInChildren<BoxCollider>(true);
            foreach (BoxCollider boxCollider in _zoneColliders)
                boxCollider.isTrigger = true;
            
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            Debug.Assert(targetCamera != null, "구역에서 사용할 시네머신 카메라를 연결해야 합니다.", this);
        }

        private void OnTriggerEnter(Collider other) => RegisterPlayer(other);

        private void OnTriggerStay(Collider other) => RegisterPlayer(other);

        private void RegisterPlayer(Collider other)
        {
            if (!enabled || targetCamera == null || _playerCollider != null) return;
            if (other is not CharacterController body) return;

            if (!body.TryGetComponent(out PlayerController player) || player.IsDead) return;

            _playerCollider = body;
            _occupant = player;
            _activationTime = Time.unscaledTime + activationDelay;
            OccupiedZones.Add(this);
        }

        private void OnTriggerExit(Collider other)
        {
            // 자식 구역 하나를 나가도 다른 자식 구역과 겹쳐 있으면 점유를 유지한다.
            if (other == _playerCollider && !HasPlayerOverlap())
                RemoveOccupancy();
        }

        private void FixedUpdate()
        {
            if (!OccupiedZones.Contains(this)) return;
            if (_occupant == null || _occupant.IsDead || _playerCollider == null
                || !_playerCollider.enabled || !_playerCollider.gameObject.activeInHierarchy || !HasPlayerOverlap())
                RemoveOccupancy();
        }

        private bool HasPlayerOverlap()
        {
            if (_playerCollider == null) return false;

            foreach (BoxCollider zone in _zoneColliders)
            {
                if (zone == null || !zone.enabled || !zone.gameObject.activeInHierarchy) continue;
                if (Physics.ComputePenetration(zone, zone.transform.position, zone.transform.rotation,
                    _playerCollider, _playerCollider.transform.position, _playerCollider.transform.rotation, out _, out _))
                    return true;
            }

            return false;
        }

        private void LateUpdate()
        {
            if (_occupant == null || Time.unscaledTime < _activationTime) return;

            // 같은 프레임의 이탈 이벤트가 모두 처리된 뒤 남아 있는 구역으로 돌아간다.
            if (OccupiedZones[OccupiedZones.Count - 1] == this)
                ActivateCamera();
        }

        private void ActivateCamera()
        {
            if (targetCamera == null || _occupant == null || _occupant.IsDead) return;
            if (_activeZone == this)
            {
                if (targetCamera.Follow != _occupant.transform)
                {
                    targetCamera.Follow = _occupant.transform;
                    targetCamera.PreviousStateIsValid = false;
                }
                return;
            }

            if (_activeZone != null) _activeZone.RestoreCamera();

            _previousPriority = targetCamera.Priority;
            _previousEnabled = targetCamera.enabled;
            
            targetCamera.Follow = _occupant.transform;
            // 전환 첫 갱신에서 현재 추적 위치로 바로 맞춘다.
            targetCamera.PreviousStateIsValid = false;
            
            targetCamera.Priority = activePriority;
            targetCamera.enabled = true;
            
            _activeZone = this;
        }

        private void RestoreCamera()
        {
            if (targetCamera == null) return;

            // 블렌드 중인 이전 카메라도 플레이어를 계속 추적한다.
            targetCamera.Priority = _previousPriority;
            targetCamera.enabled = _previousEnabled;
        }

        private void OnDisable()
        {
            RemoveOccupancy();
            if (_activeZone != this) return;

            RestoreCamera();
            _activeZone = null;
        }

        private void RemoveOccupancy()
        {
            _playerCollider = null;
            _occupant = null;
            OccupiedZones.Remove(this);
        }
    }
}
