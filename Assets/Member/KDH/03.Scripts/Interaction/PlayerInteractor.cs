using Member.KDH._03.Scripts.NpcTalk;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        public PlayerInputSO playerInput;
        public LayerMask interactLayer;
        public float searchRange = 5f;

        private Interactable target;

        private void OnEnable()
        {
            playerInput.OnInteractKeyPressed += PressKey;
        }

        private void OnDisable()
        {
            playerInput.OnInteractKeyPressed -= PressKey;
        }

        private void Update()
        {
            if (TalkManager.Instance.IsTalking)
                target = null;
            else
                target = GetNearTarget();

            InteractPrompt.Instance.SetTarget(target);
        }

        private Interactable GetNearTarget()
        {
            Collider[] cols = Physics.OverlapSphere(transform.position, searchRange, interactLayer);

            Interactable near = null;
            float minDist = float.MaxValue;

            for (int i = 0; i < cols.Length; i++)
            {
                Interactable obj = cols[i].GetComponentInParent<Interactable>();
                if (obj == null)
                    continue;

                // 물건마다 범위가 달라서 한 번 더 확인
                float dist = Vector3.Distance(transform.position, obj.transform.position);
                if (dist > obj.range)
                    continue;

                if (dist < minDist)
                {
                    minDist = dist;
                    near = obj;
                }
            }

            return near;
        }

        private void PressKey()
        {
            if (target == null)
                return;

            target.Interact();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, searchRange);
        }
    }
}
