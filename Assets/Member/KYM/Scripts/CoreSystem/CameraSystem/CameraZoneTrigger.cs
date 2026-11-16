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

        private static CameraZoneTrigger _activeZone;
        private static readonly List<CameraZoneTrigger> OccupiedZones = new();
        private readonly List<Collider> _playerContacts = new();
        private PlayerController _occupant;
        private PrioritySettings _previousPriority;
        private bool _previousEnabled;

        private void Awake()
        {
            BoxCollider[] boxColliders = GetComponentsInChildren<BoxCollider>();
            foreach (BoxCollider boxCollider in boxColliders)
                boxCollider.isTrigger = true;
            
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            Debug.Assert(targetCamera != null, "구역에서 사용할 시네머신 카메라를 연결해야 합니다.", this);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isActiveAndEnabled || targetCamera == null) return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null || player.IsDead) return;

            // 자식 트리거와 플레이어 콜라이더의 접촉마다 한 번씩 기록한다.
            _playerContacts.Add(other);
            if (_playerContacts.Count > 1) return;

            _occupant = player;
            OccupiedZones.Add(this);
            ActivateCamera();
        }

        private void OnTriggerExit(Collider other)
        {
            if (_playerContacts.Remove(other) && _playerContacts.Count == 0)
                RemoveOccupancy();
        }

        private void LateUpdate()
        {
            if (_activeZone == this || _playerContacts.Count == 0) return;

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
            _playerContacts.Clear();
            _occupant = null;
            OccupiedZones.Remove(this);
        }
    }
}
