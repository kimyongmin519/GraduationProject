using Member.KDH._03.Scripts.NpcTalk;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class PlayerInteract : MonoBehaviour
    {
        public PlayerInputSO playerInput;
        public LayerMask interactLayer;
        public float interactRange = 2.5f;

        private void OnEnable()
        {
            playerInput.OnInteractKeyPressed += Interact;
        }

        private void OnDisable()
        {
            playerInput.OnInteractKeyPressed -= Interact;
        }

        private void Interact()
        {
            if (TalkManager.Instance.IsTalking)
                return;

            IInteractable interactable = GetInteractableObject();
            if (interactable != null)
                interactable.Interact();
        }

        public IInteractable GetInteractableObject()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactRange, interactLayer);

            IInteractable closest = null;
            foreach (Collider col in colliders)
            {
                if (col.TryGetComponent(out IInteractable interactable))
                {
                    if (closest == null)
                    {
                        closest = interactable;
                    }
                    else if (Vector3.Distance(transform.position, interactable.GetTransform().position) <
                             Vector3.Distance(transform.position, closest.GetTransform().position))
                    {
                        closest = interactable;
                    }
                }
            }

            return closest;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactRange);
        }
    }
}
