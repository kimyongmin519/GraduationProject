using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Managers
{
    public class CoinDropManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO systemChannel;
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO coinPoolItem;
        [Header("코인 사운드")]
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO dropSound;
        [SerializeField] private SoundClipSO collectSound;

        [Tooltip("이 금액마다 연출용 코인을 하나씩 생성.")]
        [SerializeField, Min(1)] private int amountPerCoin = 10;

        [Tooltip("한 번의 드랍에서 생성할 최대 코인 개수.")]
        [SerializeField, Min(1)] private int maxCoinCount = 20;

        private Transform _player;

        private void Awake()
        {
            _player = FindFirstObjectByType<PlayerController>().transform;
        }

        private void OnEnable()
        {
            systemChannel.AddListener<DropCoinsEvent>(HandleDropCoins);
        }

        private void OnDisable()
        {
            systemChannel.RemoveListener<DropCoinsEvent>(HandleDropCoins);
        }

        private void HandleDropCoins(DropCoinsEvent evt)
        {
            int amount = evt.Amount;
            Vector3 position = evt.Position;
            if (amount <= 0) return;

            int count = Mathf.Min(
                Mathf.CeilToInt((float)amount / amountPerCoin),
                maxCoinCount
            );

            int amountEach = amount / count;
            int remainder = amount % count;

            for (int i = 0; i < count; i++)
            {
                int coinAmount = amountEach + (i < remainder ? 1 : 0);
                CoinPickup coin = poolManager.Pop<CoinPickup>(coinPoolItem);
                coin.OnCollectedCoin += HandleCoinCollected;
                coin.Spawn(coinAmount, position, _player);
            }

            if (soundChannel != null && dropSound != null)
                soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(position, dropSound));
        }

        private void HandleCoinCollected(CoinPickup coin)
        {
            int amount = coin.Amount;
            Vector3 position = coin.transform.position;
            
            coin.OnCollectedCoin -= HandleCoinCollected;
            poolManager.Push(coin);

            if (soundChannel != null && collectSound != null)
                soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(position, collectSound));
            
            systemChannel.RaiseEvent(CoinEvents.Collected.InitData(amount));
        }
    }
}
