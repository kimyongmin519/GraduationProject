using UnityEngine;

using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;

namespace Member.KYM.Scripts.Enemies
{
    public class FieldEnemyManager : MonoBehaviour
    {
        [SerializeField] private FieldEnemySpawnPoint[] spawnPoints;
        [SerializeField] private GameEventChannelSO fieldEnemyChannel;

        private void OnEnable() => fieldEnemyChannel?.AddListener<FieldEnemyRespawnEvent>(HandleRespawn);

        private void OnDisable() => fieldEnemyChannel?.RemoveListener<FieldEnemyRespawnEvent>(HandleRespawn);

        private void HandleRespawn(FieldEnemyRespawnEvent evt)
        {
            if (evt.Scene == gameObject.scene)
                RespawnAll();
        }

        [ContextMenu("필드 적 전체 리젠 테스트")]
        public void RespawnAll()
        {
            if (!Application.isPlaying) return;

            foreach (FieldEnemySpawnPoint spawnPoint in spawnPoints)
            {
                if (spawnPoint != null)
                    spawnPoint.Respawn();
            }
        }
    }
}
