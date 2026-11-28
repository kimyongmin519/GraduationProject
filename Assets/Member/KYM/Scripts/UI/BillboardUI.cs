using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(10000)]
    public class BillboardUI : MonoBehaviour
    {
        [Tooltip("비워두면 메인 카메라를 사용합니다.")]
        [SerializeField] private Camera targetCamera;

        [Header("회전할 축")]
        [SerializeField] private bool rotateX = true;
        [SerializeField] private bool rotateY = true;
        [SerializeField] private bool rotateZ = true;

        private Transform _cameraTransform;
        private Vector3 _initialAngles;

        private void Awake() => _initialAngles = transform.eulerAngles;

        private void OnEnable()
        {
            Camera camera = targetCamera != null ? targetCamera : Camera.main;
            _cameraTransform = camera != null ? camera.transform : null;
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null) return;

            Vector3 angles = _cameraTransform.eulerAngles;
            transform.rotation = Quaternion.Euler(
                rotateX ? angles.x : _initialAngles.x,
                rotateY ? angles.y : _initialAngles.y,
                rotateZ ? angles.z : _initialAngles.z);
        }
    }
}
