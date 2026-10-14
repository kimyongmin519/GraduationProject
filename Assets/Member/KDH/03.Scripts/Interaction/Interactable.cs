using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public abstract class Interactable : MonoBehaviour
    {
        public string promptText = "상호작용 [F]";
        public Transform promptPoint;

        public abstract void Interact();

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerInteractor>() == null)
                return;

            InteractPrompt.Instance.Show(this);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<PlayerInteractor>() == null)
                return;

            InteractPrompt.Instance.Hide(this);
        }
    }
}
