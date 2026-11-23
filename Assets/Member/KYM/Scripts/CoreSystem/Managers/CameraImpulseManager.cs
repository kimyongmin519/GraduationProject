using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Managers
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    [DisallowMultipleComponent]
    public class CameraImpulseManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField, Min(0f)] private float strength = 1f;

        private CinemachineImpulseSource _impulseSource;

        private void Awake() => _impulseSource = GetComponent<CinemachineImpulseSource>();

        private void OnEnable() => cameraChannel?.AddListener<CameraImpulseEvent>(HandleImpulse);

        private void OnDisable() => cameraChannel?.RemoveListener<CameraImpulseEvent>(HandleImpulse);

        private void HandleImpulse(CameraImpulseEvent evt)
        {
            _impulseSource.GenerateImpulseAtPositionWithVelocity(evt.Position, _impulseSource.DefaultVelocity * strength);
        }
    }
}
