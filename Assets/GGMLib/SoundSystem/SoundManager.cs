using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Audio;

namespace GGMLib.SoundSystem
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO soundItem;
        [Header("전체 사운드 먹먹한 효과")]
        [SerializeField] private AudioMixer masterMixer;
        [SerializeField] private string muffleCutoffParameter = "MuffleCutoff";
        [SerializeField, Range(20f, 22000f)] private float muffledCutoff = 800f;
        private readonly List<AudioEffectEnvelope> _muffles = new();
        private float _muffleStrength;
        [Header("시간 배율 연동")]
        [SerializeField] private string slowPitchParameter = "SlowPitch";
        private float _slowMuffleStrength;
        private float _slowPitch = 1f;

        [field: SerializeField] public GameEventChannelSO SoundChannel { get; private set; }

        private readonly Dictionary<int, SoundPlayer> _soundPlayerDict = new();
        private readonly Dictionary<SoundPlayer, int> _activePlayers = new();

        private void OnEnable()
        {
            SoundChannel.AddListener<PlaySoundEvent>(HandlePlaySoundEvent);
            SoundChannel.AddListener<StopSoundEvent>(HandleStopSoundEvent);
            SoundChannel.AddListener<MuffleSoundEvent>(HandleMuffle);
            SoundChannel.AddListener<ClearSoundMuffleEvent>(HandleClearMuffle);
            SoundChannel.AddListener<SetSoundSlowEvent>(HandleSetSlow);
        }

        private void OnDisable()
        {
            SoundChannel.RemoveListener<PlaySoundEvent>(HandlePlaySoundEvent);
            SoundChannel.RemoveListener<StopSoundEvent>(HandleStopSoundEvent);
            SoundChannel.RemoveListener<MuffleSoundEvent>(HandleMuffle);
            SoundChannel.RemoveListener<ClearSoundMuffleEvent>(HandleClearMuffle);
            SoundChannel.RemoveListener<SetSoundSlowEvent>(HandleSetSlow);
            _muffles.Clear();
            _muffleStrength = 0f;
            _slowMuffleStrength = 0f;
            _slowPitch = 1f;
            if (masterMixer != null)
            {
                masterMixer.ClearFloat(muffleCutoffParameter);
                masterMixer.ClearFloat(slowPitchParameter);
            }
            foreach (SoundPlayer player in new List<SoundPlayer>(_activePlayers.Keys))
                ReleasePlayer(player);
        }

        private void HandlePlaySoundEvent(PlaySoundEvent evt)
        {
            Vector3 position = evt.Position;
            SoundClipSO clipData = evt.ClipData?.GetPlaybackData();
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

        private void HandleMuffle(MuffleSoundEvent evt)
        {
            _muffles.Add(new AudioEffectEnvelope(evt.Strength, evt.FadeIn, evt.Duration, evt.FadeOut));
            UpdateMuffle(0f);
        }

        private void HandleClearMuffle(ClearSoundMuffleEvent evt)
        {
            _muffles.Clear();
            UpdateMuffle(0f);
        }

        private void HandleSetSlow(SetSoundSlowEvent evt)
        {
            float scale = Mathf.Clamp01(evt.TimeScale);
            _slowMuffleStrength = 1f - scale;
            float pitch = Mathf.Lerp(1f, scale, 0.25f);
            if (!Mathf.Approximately(_slowPitch, pitch) && masterMixer != null
                && masterMixer.SetFloat(slowPitchParameter, pitch))
                _slowPitch = pitch;
            UpdateMuffle(0f);
        }

        private void Update() => UpdateMuffle(Time.unscaledDeltaTime);

        private void UpdateMuffle(float deltaTime)
        {
            float strength = _slowMuffleStrength;
            for (int i = _muffles.Count - 1; i >= 0; i--)
            {
                AudioEffectEnvelope effect = _muffles[i];
                effect.Tick(deltaTime);
                if (effect.IsComplete) _muffles.RemoveAt(i);
                else strength = Mathf.Max(strength, effect.Value);
            }
            if (Mathf.Approximately(strength, _muffleStrength)) return;
            float cutoff = Mathf.Exp(Mathf.Lerp(Mathf.Log(22000f), Mathf.Log(muffledCutoff), strength));
            if (masterMixer != null && masterMixer.SetFloat(muffleCutoffParameter, cutoff))
                _muffleStrength = strength;
        }

    }
}
