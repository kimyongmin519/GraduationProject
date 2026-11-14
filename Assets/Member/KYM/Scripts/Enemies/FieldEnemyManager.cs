using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class FieldEnemyManager : MonoBehaviour
    {
        [SerializeField] private FieldEnemySpawnPoint[] spawnPoints;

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