using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerTeleportPoint : MonoBehaviour
    {
        [SerializeField] private PlayerController player;

        [ContextMenu("플레이어를 이 지점으로 이동")]
        private void TeleportPlayer()
        {
            if (player == null)
            {
                Debug.LogWarning("이동시킬 플레이어를 연결해 주세요.", this);
                return;
            }

            if (Application.isPlaying)
            {
                player.GetModule<PlayerMover>().Teleport(transform.position, transform.rotation);
                return;
            }

#if UNITY_EDITOR
            UnityEditor.Undo.RecordObject(player.transform, "플레이어 위치 이동");
            player.transform.SetPositionAndRotation(transform.position, transform.rotation);
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);
#endif
        }
    }
}
