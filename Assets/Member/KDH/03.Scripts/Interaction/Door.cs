using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class Door : MonoBehaviour
    {
        public float height = 4.6f;
        public float time = 2.5f;
        public Ease ease = Ease.InOutSine;

        [Header("Shake")]
        public float shakePower = 0.03f;
        public int shakeCount = 25;

        public bool IsOpen { get; private set; }
        private Vector3 _closedPosition;
        private MotionHandle _openMotion;
        private MotionHandle _shakeMotion;

        private void Awake() => _closedPosition = transform.localPosition;

        public void RestoreOpenState(bool isOpen)
        {
            _openMotion.TryCancel();
            _shakeMotion.TryCancel();
            IsOpen = isOpen;
            transform.localPosition = _closedPosition + (isOpen ? Vector3.up * height : Vector3.zero);
        }

        public void Open(float delay = 0f)
        {
            if (IsOpen)
                return;

            IsOpen = true;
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
