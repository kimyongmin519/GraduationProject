using System;
using System.Collections.Generic;
using GGMLib.SoundSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.SoundSystem
{
    [CreateAssetMenu(fileName = "RandomSound", menuName = "KymSO/Sound/Random Sound")]
    public class RandomSoundClipSO : SoundClipSO
    {
        [Tooltip("단일 SoundClipSO를 넣어 주세요. 선택된 SO의 볼륨, 피치, 공간 음향 설정을 사용합니다.")]
        [SerializeField] private SoundClipSO[] clips = Array.Empty<SoundClipSO>();

        public override bool HasClip
        {
            get
            {
                foreach (SoundClipSO clip in clips)
                    if (IsCandidate(clip)) return true;
                return false;
            }
        }

        public override bool IsLooping
        {
            get
            {
                foreach (SoundClipSO clip in clips)
                    if (IsCandidate(clip) && clip.loop) return true;
                return false;
            }
        }

        public override SoundClipSO GetPlaybackData()
        {
            SoundClipSO selected = null;
            int count = 0;
            foreach (SoundClipSO clip in clips)
            {
                if (!IsCandidate(clip)) continue;
                if (UnityEngine.Random.Range(0, ++count) == 0) selected = clip;
            }
            return selected;
        }

        public override IEnumerable<SoundClipSO> GetPlaybackOptions()
        {
            foreach (SoundClipSO clip in clips)
                if (IsCandidate(clip)) yield return clip;
        }

        private static bool IsCandidate(SoundClipSO clip)
            => clip != null && clip is not RandomSoundClipSO && clip.audioClip != null;
    }
}
