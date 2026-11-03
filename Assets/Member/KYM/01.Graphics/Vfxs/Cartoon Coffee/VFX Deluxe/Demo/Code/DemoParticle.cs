using UnityEngine;

namespace Member.KYM._01.Graphics.Vfxs.Cartoon_Coffee.VFX_Deluxe.Demo.Code
{
    public class DemoParticle : MonoBehaviour
    {
        public bool alignWithDirection = true;
        public bool hasCharging = true;
        public float particleSpeed = 8f;
        public float deathDelay = 0f;

        [Header("Spray Pattern:")]
        public float spreadAngle = 0f;
        public float curveFactor = 2.5f;
        public float spamDelay = 0.05f;
    }
}
