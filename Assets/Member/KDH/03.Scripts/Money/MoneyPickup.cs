using UnityEngine;

namespace Member.KDH._03.Scripts.Money
{
    [RequireComponent(typeof(SphereCollider))]
    public class MoneyPickup : MonoBehaviour
    {
        public int amount = 1;

        private void Reset()
        {
            GetComponent<SphereCollider>().isTrigger = true;
        }

        private void Awake()
        {
            gameObject.layer = LayerMask.NameToLayer("Money");
            GetComponent<SphereCollider>().isTrigger = true;
        }
    }
}
