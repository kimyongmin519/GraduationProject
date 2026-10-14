using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public interface IControlMovement
    {
        bool CanManualMove { get; set; }
        Vector3 WorldMovementDirection { get; }
        void SetMovementVelocity(Vector3 velocity);
        void SetMovementDirection(Vector2 movementInput);
        void RotateTo(Vector3 direction);
    }
}
