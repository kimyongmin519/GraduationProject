using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    [RequireComponent(typeof(SphereCollider))]
    public class InteractTrigger : MonoBehaviour
    {
        private IInteractable interactable;
        private PlayerInteract player;

        public PlayerInteract Player => player;

        private void Reset()
        {
            SphereCollider col = GetComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 2f;
        }

        private void Awake()
        {
            interactable = GetComponentInParent<IInteractable>();

            GetComponent<SphereCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerInteract playerInteract))
            {
                player = playerInteract;
                player.SetInteractable(interactable);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlayerInteract playerInteract))
            {
                playerInteract.ClearInteractable(interactable);
                player = null;
            }
        }

        private void OnDisable()
        {
            if (player != null)
            {
                player.ClearInteractable(interactable);
                player = null;
            }
        }
    }
}
