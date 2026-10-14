using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public abstract class Interactable : MonoBehaviour
    {
        public string promptText = "상호작용 [F]";
        public float range = 2f;
        public float promptHeight = 0.3f;
        public Transform promptPoint;   // 비워두면 자동으로 머리 위로 감

        public abstract void Interact();
        
        public Vector3 GetPromptPosition()
        {
            if (promptPoint != null)
                return promptPoint.position;

            Renderer rend = GetComponentInChildren<Renderer>();
            if (rend == null)
                return transform.position + Vector3.up * promptHeight;

            Bounds b = rend.bounds;
            return new Vector3(b.center.x, b.max.y + promptHeight, b.center.z);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
