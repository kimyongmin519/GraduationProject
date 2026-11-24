using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public enum DoorOpenType
    {
        Up,
        Swing
    }

    public class Door : MonoBehaviour
    {
        public DoorOpenType openType = DoorOpenType.Up;
        public float height = 4.6f;
        public float time = 2.5f;
        public Ease ease = Ease.InOutSine;

        [Header("Shake")]
        public float shakePower = 0.03f;
        public int shakeCount = 25;

        [Header("Swing")]
        public float swingAngle = 90f;

        public bool IsOpen { get; private set; }
        private Vector3 _closedPosition;
        private Quaternion _closedRotation;
        private MotionHandle _openMotion;
        private MotionHandle _shakeMotion;
        private float _openAngle;

        private void Awake()
        {
            _closedPosition = transform.localPosition;
            _closedRotation = transform.localRotation;
            _openAngle = swingAngle;
        }

        public void RestoreOpenState(bool isOpen)
        {
            _openMotion.TryCancel();
            _shakeMotion.TryCancel();
            IsOpen = isOpen;

            if (openType == DoorOpenType.Swing)
                transform.localRotation = _closedRotation * Quaternion.AngleAxis(isOpen ? _openAngle : 0f, Vector3.up);
            else
                transform.localPosition = _closedPosition + (isOpen ? Vector3.up * height : Vector3.zero);
        }

        public void OpenAwayFrom(Vector3 pusherPosition)
        {
            Vector3 local = transform.InverseTransformPoint(pusherPosition);
            _openAngle = local.z < 0f ? -Mathf.Abs(swingAngle) : Mathf.Abs(swingAngle);
            Open();
        }

        public void Open(float delay = 0f)
        {
            if (IsOpen)
                return;

            IsOpen = true;

            if (openType == DoorOpenType.Swing)
            {
                _openMotion = LMotion.Create(0f, _openAngle, time)
                    .WithDelay(delay)
                    .WithEase(ease)
                    .Bind(angle => transform.localRotation = _closedRotation * Quaternion.AngleAxis(angle, Vector3.up));
                return;
            }

            Vector3 start = transform.localPosition;

            _openMotion = LMotion.Create(start.y, start.y + height, time)
                .WithDelay(delay)
                .WithEase(ease)
                .BindToLocalPositionY(transform);

            _shakeMotion = LMotion.Shake.Create(start.x, shakePower, time)
                .WithDelay(delay)
                .WithFrequency(shakeCount)
                .WithDampingRatio(0f)
                .BindToLocalPositionX(transform);
        }

        private void OnDestroy()
        {
            _openMotion.TryCancel();
            _shakeMotion.TryCancel();
        }
    }
}
