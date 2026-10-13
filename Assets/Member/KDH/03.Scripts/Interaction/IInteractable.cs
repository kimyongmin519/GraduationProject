using UnityEngine;

namespace Script.Interaction
{
    public interface IInteractable
    {
        string PromptText { get; }
        Transform PromptPoint { get; }

        void Interact();
    }
}
