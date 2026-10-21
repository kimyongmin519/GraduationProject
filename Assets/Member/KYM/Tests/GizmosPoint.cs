using UnityEngine;

namespace Member.KYM.Tests
{
    public class GizmosPoint : MonoBehaviour
    {
        [SerializeField] private float radius = 0.05f;
        [SerializeField] private Color color = Color.red;

        #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = color;
            Gizmos.DrawSphere(transform.position, radius);
        }
        #endif
    }
}