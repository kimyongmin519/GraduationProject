using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    public class WeaponGroundCorrection : MonoBehaviour
    {
        [SerializeField] private Transform weaponRoot;
        [SerializeField] private Transform weaponDesiredPose;
        [SerializeField] private Transform weaponCorrectedPose;
        [SerializeField] private Transform[] bladeProbePoints;
        [SerializeField] private LayerMask groundMask;

        [SerializeField, Min(0.01f)] private float probeHeight = 0.6f;
        [SerializeField, Min(0f)] private float clearance = 0.03f;
        [SerializeField, Min(0f)] private float maxLift = 0.3f;
        [SerializeField, Min(0f)] private float recoverySpeed = 1.5f;

        private Vector3[] _localProbePoints;
        private float _currentLift;

        private void Awake()
        {
            _localProbePoints = new Vector3[bladeProbePoints.Length];

            for (int i = 0; i < bladeProbePoints.Length; i++)
                _localProbePoints[i] = weaponRoot.InverseTransformPoint(bladeProbePoints[i].position);
        }

        private void LateUpdate()
        {
            float requiredLift = 0f;

            foreach (Vector3 localPoint in _localProbePoints)
            {
                Vector3 point = weaponDesiredPose.TransformPoint(localPoint);
                Vector3 origin = point + Vector3.up * probeHeight;

                if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                        probeHeight + clearance, groundMask, QueryTriggerInteraction.Ignore))
                    continue;

                float lift = hit.point.y + clearance - point.y;
                requiredLift = Mathf.Max(requiredLift, lift);
            }

            requiredLift = Mathf.Min(requiredLift, maxLift);

            // 바닥을 벗어나면 원래 자세로 부드럽게 돌아갑니다.
            _currentLift = requiredLift > _currentLift
                ? requiredLift
                : Mathf.MoveTowards(_currentLift, requiredLift, recoverySpeed * Time.deltaTime);

            // 무기가 기울어져 있어도 월드 위쪽으로 들어 올립니다.
            weaponCorrectedPose.localPosition =
                weaponDesiredPose.InverseTransformVector(Vector3.up * _currentLift);
        }

        private void OnDisable()
        {
            _currentLift = 0f;
            weaponCorrectedPose.localPosition = Vector3.zero;
        }
    }
}