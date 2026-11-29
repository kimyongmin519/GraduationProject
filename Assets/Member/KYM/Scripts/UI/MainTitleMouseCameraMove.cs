using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Member.KYM.Scripts.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemachineCamera))]
    public sealed class MainTitleMouseCameraMove : CinemachineExtension
    {
        [Header("마우스에 따른 카메라 최대 이동량")]
        [SerializeField] private Vector2 maxOffset = new(0.22f, 0.12f);
        [SerializeField, Min(0f)] private float smoothTime = 0.35f;

        private Vector2 _offset;
        private Vector2 _velocity;

        protected override void OnEnable()
        {
            base.OnEnable();
            _offset = Vector2.zero;
            _velocity = Vector2.zero;
        }

        private void Update()
        {
            if (!Application.isPlaying || Screen.width <= 0 || Screen.height <= 0)
                return;

            Vector2 mousePosition = Application.isFocused && Mouse.current != null
                ? Mouse.current.position.ReadValue()
                : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

            Vector2 normalizedPosition = new(
                Mathf.Clamp(mousePosition.x / Screen.width * 2f - 1f, -1f, 1f),
                Mathf.Clamp(mousePosition.y / Screen.height * 2f - 1f, -1f, 1f));

            Vector2 targetOffset = Vector2.Scale(normalizedPosition, maxOffset);
            _offset = smoothTime <= 0f
                ? targetOffset
                : Vector2.SmoothDamp(
                    _offset, targetOffset, ref _velocity,
                    smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);

        }

        protected override void PostPipelineStageCallback(
            CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize) return;

            // 현재 카메라가 바라보는 방향을 기준으로 화면의 좌우·상하로 이동한다.
            state.PositionCorrection += state.GetFinalOrientation() * new Vector3(_offset.x, _offset.y, 0f);
        }

        private void OnDisable()
        {
            _offset = Vector2.zero;
            _velocity = Vector2.zero;
        }

        private void OnValidate()
        {
            maxOffset = new Vector2(
                Mathf.Max(0f, maxOffset.x),
                Mathf.Max(0f, maxOffset.y));
            smoothTime = Mathf.Max(0f, smoothTime);
        }
    }
}
