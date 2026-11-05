using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.UI;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    public class BossHealthBarController : MonoBehaviour //구조 엉망이라 나중에 수정할 예정
    {
        [SerializeField] private AbstractEnemy boss;
        [SerializeField] private BossIntroController intro;
        [SerializeField] private BossZone zone;
        [SerializeField] private BossHealthBarUI healthBar;

        private PlayerController _player;
        private bool _introCompleted;

        private void OnEnable()
        {
            intro.OnIntroCompleted += HandleIntroCompleted;
            zone.OnPlayerEnter += HandlePlayerEnter;
            zone.OnPlayerExit += HandlePlayerExit;
            boss.OnDeath.AddListener(HandleBossDeath);
        }

        private void HandlePlayerEnter(PlayerController player)
        {
            _player = player;
            _player.OnDeath.AddListener(HandlePlayerExit);
            ShowIfReady();
        }

        private void HandleIntroCompleted()
        {
            _introCompleted = true;
            ShowIfReady();
        }

        private void ShowIfReady()
        {
            if (_introCompleted && _player != null && !_player.IsDead && !boss.IsDead)
                healthBar.Bind(boss.Health, boss.EnemyData.DisplayName);
        }

        private void HandleBossDeath() => healthBar.PlayDefeat(boss.Health);

        private void HandlePlayerExit()
        {
            if (_player != null) _player.OnDeath.RemoveListener(HandlePlayerExit);
            _player = null;
            healthBar.Hide(boss.Health);
        }

        private void OnDisable()
        {
            intro.OnIntroCompleted -= HandleIntroCompleted;
            zone.OnPlayerEnter -= HandlePlayerEnter;
            zone.OnPlayerExit -= HandlePlayerExit;
            boss.OnDeath.RemoveListener(HandleBossDeath);
            HandlePlayerExit();
        }
    }
}
