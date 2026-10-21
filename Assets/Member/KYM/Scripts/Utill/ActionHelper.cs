namespace Member.KYM.Scripts.Utill
{
    using UnityEngine;

    public static class ActionHelper
    {
        public static Vector3 CalculateHitNormal(Vector3 castPosition, Vector3 hitPoint, Vector3 fallbackNormal)
        {
            Vector3 direction = castPosition - hitPoint;
            return direction.sqrMagnitude < 0.0001f
                ? fallbackNormal.normalized : direction.normalized;
        }
    }
}
