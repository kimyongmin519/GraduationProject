using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    // 물건 자식에 붙이면 감지용 콜라이더는 알아서 생김
    [RequireComponent(typeof(SphereCollider))]
    public class InteractTrigger : MonoBehaviour
    {
        private IInteractable interactable;
        private PlayerInteract player;

        private void Reset()
        {
            SphereCollider col = GetComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 2f;
        }

        private void Awake()
        {
            interactable = GetComponentInParent<IInteractable>();

            // Is Trigger 깜빡해도 되게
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

        // 아이템 주워서 사라질 때는 Exit가 안 불려서 여기서 정리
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
