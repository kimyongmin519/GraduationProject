using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    [RequireComponent(typeof(AudioListener))]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(10000)]
    public class PlayerAudioListenerModule : MonoBehaviour, IModule
    {
        [SerializeField] private Vector3 offset = Vector3.up * 1.5f;

        private Transform _ownerTransform;
        private Camera _camera;
        private AudioListener _listener;
        private AudioListener _cameraListener;
        private bool _previousCameraListenerEnabled;

        public void Initialize(ModuleOwner owner)
        {
            _ownerTransform = owner.transform;
            _camera = Camera.main;
            _listener = GetComponent<AudioListener>();
            if (_camera != null) _camera.TryGetComponent(out _cameraListener);
            EnableListener();
            UpdateTransform();
        }

        private void OnEnable()
        {
            if (_listener != null) EnableListener();
        }

        private void EnableListener()
        {
            if (_cameraListener != null)
            {
                _previousCameraListenerEnabled = _cameraListener.enabled;
                _cameraListener.enabled = false;
            }
            _listener.enabled = true;
        }

        private void LateUpdate() => UpdateTransform();

        private void UpdateTransform()
        {
            if (_ownerTransform == null) return;
            transform.position = _ownerTransform.position + offset;
            if (_camera != null) transform.rotation = _camera.transform.rotation;
        }

        private void OnDisable()
        {
            if (_listener == null) return;
            _listener.enabled = false;
            if (_cameraListener != null) _cameraListener.enabled = _previousCameraListenerEnabled;
        }
    }
}
