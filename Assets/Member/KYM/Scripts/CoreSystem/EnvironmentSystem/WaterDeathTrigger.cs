using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    [RequireComponent(typeof(BoxCollider))]
    public class WaterDeathTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other is CharacterController && other.TryGetComponent(out PlayerController player))
                player.KillFromEnvironment();
        }
    }
}
