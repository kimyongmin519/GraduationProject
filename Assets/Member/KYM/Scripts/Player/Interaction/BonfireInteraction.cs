using System.Threading.Tasks;
using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.PJM.Scripts.UI;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Interaction
{
    public class BonfireInteraction : MonoBehaviour, IAnimatedInteractable
    {
        private static readonly HashSet<int> LitCheckpointIds = new();

        [SerializeField, Min(0)] private int checkpointId;

        public int CheckpointId => checkpointId;

        [field:Tooltip("여기서는 인터랙션 포인터가 상호작용의 중심이 된다.")]
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field:SerializeField] public Transform RespawnPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }
        [field: SerializeField] public AnimParamSO SitAnimParam { get; private set; }
        [field: SerializeField] public AnimParamSO StandAnimParam { get; private set; }
        [SerializeField] private GameObject fireEffect;
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolItemSO ignitionEffect;
        [SerializeField] private GameEventChannelSO fieldEnemyChannel;

        public bool IsLit => fireEffect != null && fireEffect.activeSelf;

        [field: Header("불 지피는거 관련")]
        [field: SerializeField] private float litUIDelay;
        [field: SerializeField] private float interactPosRadius;
        

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetLitCheckpoints()
        {
            LitCheckpointIds.Clear();
        }

        internal static int[] GetLitCheckpointIds()
        {
            var ids = new int[LitCheckpointIds.Count];
            LitCheckpointIds.CopyTo(ids);
            return ids;
        }

        internal static void RestoreLitCheckpoints(int[] ids)
        {
            LitCheckpointIds.Clear();
            if (ids != null) LitCheckpointIds.UnionWith(ids);
        }

        private void Start()
        {
            if (fireEffect != null && LitCheckpointIds.Contains(checkpointId))
                fireEffect.SetActive(true);
        }

        public bool CanInteract()
        {
            return InteractionPoint != null && fireEffect != null && (IsLit || InteractAnimParam != null);
        }

        public void Interact() => TryLight();

        public void CompleteRest() => fieldEnemyChannel?.RaiseEvent(new FieldEnemyRespawnEvent(gameObject.scene));

        public bool TryLight()
        {
            if (!CanInteract() || fireEffect.activeSelf) return false;

            fireEffect.SetActive(true);
            LitCheckpointIds.Add(checkpointId);
            if (createChannel != null && ignitionEffect != null)
            {
                createChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                    ignitionEffect, fireEffect.transform.position, Quaternion.identity));
            }

            ShowBonfireLitUI();
            return true;
        }

        private async void ShowBonfireLitUI()
        {
            await Awaitable.WaitForSecondsAsync(litUIDelay);
            IndicatorEvents.BonfireLit();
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
            return fireEffect != null && fireEffect.activeSelf ? "화톳불에서 쉬기" : "모닥불 피우기";
        }

        public Transform GetTransform() => transform;
    }
}
