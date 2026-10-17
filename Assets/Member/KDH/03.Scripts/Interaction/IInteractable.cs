using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public interface IInteractable
    {
        void Interact();
        string GetInteractText();
        Transform GetTransform();
    }
}
