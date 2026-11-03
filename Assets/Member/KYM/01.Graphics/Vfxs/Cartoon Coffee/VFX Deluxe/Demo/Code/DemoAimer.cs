using UnityEngine;

namespace Member.KYM._01.Graphics.Vfxs.Cartoon_Coffee.VFX_Deluxe.Demo.Code
{
    public class DemoAimer : MonoBehaviour
    {
        Transform arm;

        void Start()
        {
            arm = transform.Find("Arm");
        }

        void LateUpdate()
        {
            HandleAiming();
        }

        void HandleAiming()
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = arm.position.z;
            arm.eulerAngles = new Vector3(0, 0, Vector2.SignedAngle(Vector2.right, mousePosition - transform.position));
        }
    }
}