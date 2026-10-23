using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Money
{
    public class MoneyCollector : MonoBehaviour
    {
        public float pullRange = 4f;
        public float flySpeed = 12f;
        public float pickupDistance = 0.5f;
        public float playerBodyHeight = 1f;
        public int maxMoneyCount = 50;

        private Transform player;
        private int moneyLayer;
        private Collider[] nearMoney;

        private void Awake()
        {
            nearMoney = new Collider[maxMoneyCount];
        }

        private void Start()
        {
            player = FindFirstObjectByType<PlayerController>().transform;
            moneyLayer = LayerMask.GetMask("Money");
        }

        private void Update()
        {
            Vector3 playerBody = player.position + Vector3.up * playerBodyHeight;
            int count = Physics.OverlapSphereNonAlloc(playerBody, pullRange, nearMoney, moneyLayer, QueryTriggerInteraction.Collide);

            for (int i = 0; i < count; i++)
            {
                if (!nearMoney[i].TryGetComponent(out MoneyPickup pickup))
                    continue;

                Transform moneyObject = pickup.transform;
                moneyObject.position = Vector3.MoveTowards(moneyObject.position, playerBody, flySpeed * Time.deltaTime);

                if (Vector3.Distance(moneyObject.position, playerBody) < pickupDistance)
                {
                    MoneyManager.Instance.Add(pickup.amount);
                    Destroy(pickup.gameObject);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (player == null)
                return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(player.position + Vector3.up * playerBodyHeight, pullRange);
        }
    }
}
