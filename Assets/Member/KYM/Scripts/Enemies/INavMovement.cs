using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    public interface INavMovement
    {
        NavMeshAgent NavAgent { get; }
        Vector3 Velocity { get; set; }
        float Speed { get; set; }
        float StopDistance { get; }
        bool IsStopped { get; set; }
        bool IsArrived { get; } //get만 준다
        bool IsTurning { get; }
        float RemainingTurnAngle { get; }

        bool BeginTurn(Transform target, float tolerance);
        void ApplyTurnRotation(float angle);
        void CancelTurn();
        
        void SetDestination(Vector3 destination);
    }
}
