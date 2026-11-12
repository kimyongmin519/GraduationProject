using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KYM.Tests
{
    public class BonfireInteractionTest : MonoBehaviour, IAnimatedInteractable
    {
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }
        [SerializeField] private GameObject fireEffect;

        public bool CanInteract()
        {
            return InteractionPoint != null && InteractAnimParam != null
                && fireEffect != null && !fireEffect.activeSelf;
        }

        public void Interact()
        {
            if (!CanInteract()) return;

            fireEffect.SetActive(true);
        }

        public string GetInteractText()
        {
            return fireEffect != null && fireEffect.activeSelf ? "불이 켜진 모닥불" : "모닥불 피우기";
        }

        public Transform GetTransform() => transform;
    }
}
