using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.AnimationSystem
{
    [DisallowMultipleComponent]
    public sealed class GlitchSpiritFollow : MonoBehaviour
    {
        [Header("플레이어 추적")]
        [SerializeField] private Transform player;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.55f, 1.55f, -0.45f);
        [SerializeField, Min(0.01f)] private float followTime = 0.16f;
        [SerializeField, Min(0f)] private float minimumDistance = 0.68f;

        [Header("손 지연")]
        [SerializeField] private Transform handLag;
        [SerializeField, Min(0.01f)] private float handFollowTime = 0.06f;
        [SerializeField, Min(0f)] private float maxHandLag = 0.09f;

        private Vector3 _velocity;
        private Vector3 _handOffset;
        private float _orbitAngle;

        private void OnEnable()
        {
            _velocity = Vector3.zero;
            _handOffset = Vector3.zero;
            handLag.localPosition = Vector3.zero;
            Vector3 offset = player.TransformVector(shoulderOffset);
            _orbitAngle = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            transform.SetPositionAndRotation(KeepDistance(player.position + offset), FacingRotation());
        }

        private void LateUpdate()
        {
            if (player == null || Time.deltaTime <= 0f)
                return;

            Follow(Time.deltaTime);
        }

        private void Follow(float deltaTime)
        {
            Vector3 previous = transform.position;
            float blend = 1f - Mathf.Exp(-deltaTime / followTime);
            Vector3 offset = player.TransformVector(shoulderOffset);
            float targetAngle = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            _orbitAngle = Mathf.LerpAngle(_orbitAngle, targetAngle, blend);

            Vector3 target = player.position + offset;
            Vector3 position = Vector3.SmoothDamp(previous, target, ref _velocity, followTime, Mathf.Infinity, deltaTime);
            position = KeepDistance(position);
            transform.SetPositionAndRotation(position, Quaternion.Slerp(transform.rotation, FacingRotation(), blend));

            // 손 자체의 로컬 좌표는 타임라인에 맡기고 공통 부모에만 지연을 적용한다.
            float decay = Mathf.Exp(-deltaTime / handFollowTime);
            _handOffset = Vector3.ClampMagnitude((_handOffset + (previous - position)) * decay, maxHandLag);
            handLag.localPosition = handLag.parent.InverseTransformVector(_handOffset);
        }

        private Vector3 KeepDistance(Vector3 position)
        {
            // 급회전 중에도 플레이어 중심을 가로지르지 않도록 회전하는 접선 바깥에 머문다.
            Vector3 outward = Quaternion.Euler(0f, _orbitAngle, 0f) * Vector3.forward;
            float distance = Vector3.Dot(position - player.position, outward);
            if (distance >= minimumDistance)
                return position;

            _velocity -= outward * Mathf.Min(0f, Vector3.Dot(_velocity, outward));
            return position + outward * (minimumDistance - distance);
        }

        private Quaternion FacingRotation()
        {
            // 모델의 정면은 로컬 -Z 방향이다.
            return player.rotation * Quaternion.Euler(0f, 180f, 0f);
        }
    }
}
