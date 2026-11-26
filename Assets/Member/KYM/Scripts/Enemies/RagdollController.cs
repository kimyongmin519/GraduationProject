using System.Collections.Generic;
using Member.KYM.Scripts.Agents;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class RagdollController : MonoBehaviour, IModule
    {
        private Rigidbody[] _ragdollRigidbodies;
        private Collider[] _ragdollColliders;
        private IRenderer _renderer;
        private INavMovement _navMovement;

        public bool IsRagdollActive { get; private set; }

        public void Initialize(ModuleOwner owner)
        {
            _renderer = owner.GetModule<IRenderer>();
            _navMovement = owner.GetModule<INavMovement>();

            //래그돌에 붙은 리지드바디 전부 가져온다.
            _ragdollRigidbodies = _renderer.Animator.GetComponentsInChildren<Rigidbody>();
            List<Collider> colliders = new List<Collider>();

            foreach (var rb in _ragdollRigidbodies)
            {
                colliders.AddRange(rb.GetComponents<Collider>());
            }
            _ragdollColliders = colliders.ToArray();

            SetRagdollActive(false);
        }

        private void SetRagdollActive(bool isActive)
        {
            IsRagdollActive = isActive;
            foreach(var rb in _ragdollRigidbodies)
                rb.isKinematic = !isActive;
            foreach (var c in _ragdollColliders)
                c.enabled = isActive;
        }

        private Rigidbody GetClosestRigidbody(Vector3 point)
        {
            Rigidbody closest = null;
            float minSqrDist = float.MaxValue;

            foreach (var rb in _ragdollRigidbodies)
            {
                float sqrDist = Vector3.SqrMagnitude(rb.position - point);
                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    closest = rb;
                }
            }
            return closest;
        }

        public void EnableRagdoll(Vector3 hitPoint, Vector3 hitNormal, float force)
        {
            if (IsRagdollActive) return; //이미 래그돌이 켜졌다면 무시

            if (_renderer != null) _renderer.Animator.enabled = false;
            if (_navMovement != null) _navMovement.NavAgent.enabled = false; //네비 꺼주기

            SetRagdollActive(true); //래그돌 키고

            foreach (Rigidbody rb in _ragdollRigidbodies)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Rigidbody targetRb = GetClosestRigidbody(hitPoint);
            if (targetRb != null)
            {
                //노말에 - 값 붙여서 타격방향으로 날려보낸다.
                targetRb.AddForce(-hitNormal * force, ForceMode.Impulse);
            }
        }
    }
}
