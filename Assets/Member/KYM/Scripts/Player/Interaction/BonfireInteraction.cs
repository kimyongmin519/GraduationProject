using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.PJM.Scripts.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.Player.Interaction
{
    public class BonfireInteraction : MonoBehaviour, IAnimatedInteractable
    {
        [field:Tooltip("여기서는 인터랙션 포인터가 상호작용의 중심이 된다.")]
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field:SerializeField] public Transform RespawnPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }
        [SerializeField] private GameObject fireEffect;
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolItemSO ignitionEffect;

        [field: SerializeField] private float interactPosRadius;
        

        public bool CanInteract()
        {
            return InteractionPoint != null && InteractAnimParam != null
                && fireEffect != null && !fireEffect.activeSelf;
        }

        public void Interact() => TryLight();

        public bool TryLight()
        {
            if (!CanInteract()) return false;

            fireEffect.SetActive(true);
            if (createChannel != null && ignitionEffect != null)
            {
                createChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                    ignitionEffect, fireEffect.transform.position, Quaternion.identity));
            }

            IndicatorEvents.BonfireLit();
            return true;
        }

        
        public Pose GetInteractionPose(Vector3 playerPos)
        {
            Vector3 center = InteractionPoint.position;
            Vector3 outward = playerPos - center;
            outward.y = 0f;

            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.ProjectOnPlane(InteractionPoint.forward, Vector3.up).normalized;

            Vector3 position = center + outward * interactPosRadius;
            Quaternion rotation = Quaternion.LookRotation(-outward, Vector3.up);
            return new Pose(position, rotation);
        }

        public string GetInteractText()
        {
            return fireEffect != null && fireEffect.activeSelf ? "불이 켜진 모닥불" : "모닥불 피우기";
        }

        public Transform GetTransform() => transform;
    }
}
