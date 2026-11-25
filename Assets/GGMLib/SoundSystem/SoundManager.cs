using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;

namespace GGMLib.SoundSystem
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO soundItem;

        [field: SerializeField] public GameEventChannelSO SoundChannel { get; private set; }

        private readonly Dictionary<int, SoundPlayer> _soundPlayerDict = new();
        private readonly Dictionary<SoundPlayer, int> _activePlayers = new();

        private void OnEnable()
        {
            SoundChannel.AddListener<PlaySoundEvent>(HandlePlaySoundEvent);
            SoundChannel.AddListener<StopSoundEvent>(HandleStopSoundEvent);
        }

        private void OnDisable()
        {
            SoundChannel.RemoveListener<PlaySoundEvent>(HandlePlaySoundEvent);
            SoundChannel.RemoveListener<StopSoundEvent>(HandleStopSoundEvent);
            foreach (SoundPlayer player in new List<SoundPlayer>(_activePlayers.Keys))
                ReleasePlayer(player);
        }

        private void HandlePlaySoundEvent(PlaySoundEvent evt)
        {
            Vector3 position = evt.Position;
            SoundClipSO clipData = evt.ClipData;
            int channelNumber = evt.ChannelNumber;
            if (clipData == null || clipData.audioClip == null)
            {
                Debug.LogWarning("재생할 사운드 클립을 연결해야 합니다.", this);
                return;
            }

            if (clipData.loop && channelNumber <= 0)
            {
                Debug.LogWarning($"반복음에는 양수 채널 번호가 필요합니다: {clipData.name}", this);
                return;
            }

            if (clipData.loop && _soundPlayerDict.TryGetValue(channelNumber, out SoundPlayer previous))
                ReleasePlayer(previous);

            SoundPlayer player = poolManager.Pop<SoundPlayer>(soundItem);
            player.transform.position = position;
            _activePlayers.Add(player, clipData.loop ? channelNumber : 0);
            if (clipData.loop) _soundPlayerDict.Add(channelNumber, player);
            player.OnSoundFinished += HandleSoundFinish;
            player.PlaySound(clipData);
        }

        private void HandleSoundFinish(SoundPlayer player)
        {
            ReleasePlayer(player);
        }

        private void ReleasePlayer(SoundPlayer player)
        {
            if (!_activePlayers.Remove(player, out int channelNumber)) return;
            if (channelNumber > 0) _soundPlayerDict.Remove(channelNumber);
            player.OnSoundFinished -= HandleSoundFinish;
            player.ForceStopSound();
            poolManager.Push(player);
        }

        private void HandleStopSoundEvent(StopSoundEvent evt)
        {
            if (_soundPlayerDict.TryGetValue(evt.ChannelNumber, out SoundPlayer player))
                ReleasePlayer(player);
        }

    }
}
