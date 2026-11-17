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

        public void Open(float delay = 0f)
        {
            if (IsOpen)
                return;

            IsOpen = true;
            Vector3 start = transform.localPosition;

            LMotion.Create(start.y, start.y + height, time)
                .WithDelay(delay)
                .WithEase(ease)
                .BindToLocalPositionY(transform);

            LMotion.Shake.Create(start.x, shakePower, time)
                .WithDelay(delay)
                .WithFrequency(shakeCount)
                .WithDampingRatio(0f)
                .BindToLocalPositionX(transform);
        }
    }
}
