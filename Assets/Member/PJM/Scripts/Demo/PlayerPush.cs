using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    public class PlayerPush : MonoBehaviour
    {
        public float pushPower = 2.0f;
        public LayerMask pushableLayer;

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            Rigidbody body = hit.collider.attachedRigidbody;

            if (body == null 
                || body.isKinematic 
                || hit.moveDirection.y < -0.3f 
                || ((1 << hit.gameObject.layer) & pushableLayer.value) == 0)
                return;
            
            Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

            body.linearVelocity = pushDir * pushPower;
        }
    }
}