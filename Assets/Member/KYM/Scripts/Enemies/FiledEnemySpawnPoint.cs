using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class FieldEnemySpawnPoint : MonoBehaviour
    {
        [SerializeField] private AbstractEnemy enemyPrefab;
        private AbstractEnemy _spawnedEnemy;

        private void Start()
        {
            Respawn();
        }

        [ContextMenu("필드 적 리젠 테스트")]
        public void Respawn()
        {
            if (!Application.isPlaying || enemyPrefab == null) return;

            if (_spawnedEnemy != null)
            {
                _spawnedEnemy.gameObject.SetActive(false);
                Destroy(_spawnedEnemy.gameObject);
            }

            _spawnedEnemy = Instantiate(enemyPrefab, transform.position, transform.rotation, transform);
        }
    }
}