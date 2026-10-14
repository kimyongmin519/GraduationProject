using Member.KYM.Scripts.Player;
using Script.NpcTalk;
using TMPro;
using UnityEngine;

namespace Script.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        public PlayerInputSO playerInput;
        public float range = 2.5f;
        public LayerMask interactLayer;

        public GameObject promptObject;
        public TMP_Text promptText;

        private IInteractable target;
        private Camera cam;

        private void Awake()
        {
            cam = Camera.main;
            promptObject.SetActive(false);
        }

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
            {
                target = null;
                promptObject.SetActive(false);
                return;
            }

            target = GetNearTarget();

            if (target == null)
            {
                promptObject.SetActive(false);
                return;
            }

            promptObject.SetActive(true);
            promptText.text = target.PromptText;
            promptObject.transform.position = cam.WorldToScreenPoint(target.PromptPoint.position);
        }

        private IInteractable GetNearTarget()
        {
            Collider[] cols = Physics.OverlapSphere(transform.position, range, interactLayer);

            IInteractable near = null;
            float minDist = float.MaxValue;

            for (int i = 0; i < cols.Length; i++)
            {
                IInteractable obj = cols[i].GetComponentInParent<IInteractable>();
                if (obj == null)
                    continue;

                float dist = Vector3.Distance(transform.position, cols[i].transform.position);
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
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
