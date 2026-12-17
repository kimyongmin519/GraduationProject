using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    // 내일 CinemachineExtension 공부해야함
    public class PlayerCameraController : CinemachineExtension
    {
        [SerializeField] private GameEventChannelSO playerChannel;

        [Header("락온 카메라")]
        [SerializeField, Range(0f, 1f)] private float targetWeight = 0.3f;
        [SerializeField,Min(0.01f)] private float smoothTime = 3f;
        private Vector3 _currentOffset;
        private Vector3 _offsetVelocity;
        
        private Transform _lockOnTarget;

        protected override void OnEnable()
        {
            base.OnEnable();
            playerChannel.AddListener<PlayerLockOnChangedEvent>(HandleLockOnChanged);
        }

        private void OnDisable()
        {
            playerChannel.RemoveListener<PlayerLockOnChangedEvent>(HandleLockOnChanged);
            _lockOnTarget = null;
            
            _currentOffset = Vector3.zero;
            _offsetVelocity = Vector3.zero;
        }

        private void HandleLockOnChanged(PlayerLockOnChangedEvent evt)
        {
            _lockOnTarget = evt.Target != null ? evt.Target.transform : null;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, 
            ref CameraState state, float deltaTime)
        {
            if (vcam.Follow == null) return;
            
            Vector3 targetOffset = GetLockOnOffset(vcam.Follow.position);

            if (deltaTime < 0f)
            {
                _currentOffset = targetOffset;
                _offsetVelocity = Vector3.zero;
            }
            else if (deltaTime > 0f)
            {
                _currentOffset = Vector3.SmoothDamp(
                    _currentOffset,
                    targetOffset,
                    ref _offsetVelocity,
                    smoothTime,
                    Mathf.Infinity,
                    deltaTime);
            }
            
            if (stage != CinemachineCore.Stage.Finalize || vcam.Follow == null)
                return;
            
            state.PositionCorrection += _currentOffset;
        }

        private Vector3 GetLockOnOffset(Vector3 followPosition)
        {
            if (_lockOnTarget == null)
                return Vector3.zero;

            Vector3 direction = _lockOnTarget.position - followPosition;
            direction.y = 0f;

            return direction * targetWeight;
        }
    }
}
