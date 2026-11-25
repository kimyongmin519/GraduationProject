using System;
using GGMLib.SoundSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    [CreateAssetMenu(fileName = "FootstepSoundProfile", menuName = "KymSO/Sound/Footstep Sound Profile")]
    public class FootstepSoundProfileSO : ScriptableObject
    {
        [Serializable]
        private struct FootstepSoundEntry
        {
            public GroundSurfaceType SurfaceType;
            public SoundClipSO Sound;
        }

        [SerializeField] private SoundClipSO defaultSound;
        [SerializeField] private FootstepSoundEntry[] surfaceSounds = Array.Empty<FootstepSoundEntry>();

        public SoundClipSO GetSound(GroundSurfaceType surfaceType)
        {
            foreach (FootstepSoundEntry entry in surfaceSounds)
            {
                if (entry.SurfaceType == surfaceType && entry.Sound != null)
                    return entry.Sound;
            }

            return defaultSound;
        }
    }
}
