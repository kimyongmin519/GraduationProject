using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.UI;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    public class BossHealthBarController : MonoBehaviour //구조 엉망이라 나중에 수정할 예정
    {
        [SerializeField] private BossIntroController intro;
        [SerializeField] private BossZone zone;
        [SerializeField] private BossHealthBarUI healthBar;

        private PlayerController _player;
        private AbstractEnemy _boss;

        private void OnEnable()
        {
            intro.OnBossIntroCompleted += HandleBossIntroCompleted;
            zone.OnPlayerEnter += HandlePlayerEnter;
            zone.OnPlayerExit += HandlePlayerExit;
            if (intro.SpawnedBoss != null)
                HandleBossIntroCompleted(intro.SpawnedBoss);
        }

        private void HandlePlayerEnter(PlayerController player)
        {
            _player = player;
            _player.OnDeath.AddListener(HandlePlayerExit);
            ShowIfReady();
        }

        private void HandleBossIntroCompleted(AbstractEnemy boss)
        {
            _boss = boss;
            _boss.OnDeath.AddListener(HandleBossDeath);
            ShowIfReady();
        }

        private void ShowIfReady()
        {
            if (_boss != null && !_boss.IsDead && _player != null && !_player.IsDead)
                healthBar.Bind(_boss.Health, _boss.EnemyData.DisplayName);
        }

        private void HandleBossDeath() => healthBar.PlayDefeat(_boss.Health);

        private void HandlePlayerExit()
        {
            if (_player != null) _player.OnDeath.RemoveListener(HandlePlayerExit);
            _player = null;
            if (_boss != null)
                healthBar.Hide(_boss.Health);
        }

        private void OnDisable()
        {
            intro.OnBossIntroCompleted -= HandleBossIntroCompleted;
            zone.OnPlayerEnter -= HandlePlayerEnter;
            zone.OnPlayerExit -= HandlePlayerExit;
            if (_boss != null)
                _boss.OnDeath.RemoveListener(HandleBossDeath);
            HandlePlayerExit();
            _boss = null;
        }
    }
}
