using System.Collections.Generic;
using UnityEngine;

namespace GGMLib.SoundSystem
{
    public enum AudioTypes
    {
        Sfx,Music
    }
    
    [CreateAssetMenu(fileName = "Sound clip data", menuName = "Lib/Sound/Clip data", order = 10)]
    public class SoundClipSO : ScriptableObject
    {
        public AudioTypes audioTypes;
        public AudioClip audioClip;
        public bool loop = false;
        public bool randomizePitch = false;

        [Range(0, 1f)] 
        public float randomPitchModifier;

        [Range(0f, 1f)]
        public float volume = 1f;
        
        [Range(0.1f, 3f)]
        public float pitch = 1f;

        [Header("공간 음향 설정")]
        public bool is3D;
        [Tooltip("재생 요청에서 전달한 주체를 따라갑니다. 주체가 없으면 최초 위치에서 재생합니다.")]
        public bool followSource;
        [Min(0.01f)] public float minDistance = 2f;
        [Min(0.01f)] public float maxDistance = 20f;

        public virtual bool HasClip => audioClip != null;
        public virtual bool IsLooping => loop;
        public virtual SoundClipSO GetPlaybackData() => this;
        public virtual IEnumerable<SoundClipSO> GetPlaybackOptions()
        {
            yield return this;
        }
    }
}
