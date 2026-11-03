using UnityEngine;

namespace Member.KYM.Tests
{
    public class GizmosPoint : MonoBehaviour
    {
        [SerializeField] private float radius = 0.05f;
        [SerializeField] private Color color = Color.red;
        [SerializeField] private bool drawGizmos = true;

        #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!drawGizmos) return;
            
            Gizmos.color = color;
            Gizmos.DrawSphere(transform.position, radius);
        }
        #endif
    }
}