using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    [RequireComponent(typeof(BoxCollider))]
    [DisallowMultipleComponent]
    public class BoxColliderGizmo : MonoBehaviour
    {
        [Header("기즈모 설정")]
        [SerializeField] private bool showGizmo = true;
        [SerializeField] private Color gizmoColor = Color.green;

        private void OnDrawGizmos()
        {
            if (!showGizmo) return;

            BoxCollider box = GetComponent<BoxCollider>();
            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireCube(box.center, box.size);

            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
    }
}
