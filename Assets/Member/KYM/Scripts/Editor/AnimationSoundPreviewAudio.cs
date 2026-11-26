using System;
using System.Reflection;
using GGMLib.SoundSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    // Unity의 에디터 미리듣기 API에 대한 버전 의존성을 이 파일에 한정한다.
    internal static class AnimationSoundPreviewAudio
    {
        private static readonly Type AudioUtil = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
        private static readonly MethodInfo PlayMethod = AudioUtil?.GetMethod("PlayPreviewClip",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null,
            new[] { typeof(AudioClip), typeof(int), typeof(bool) }, null);
        private static readonly MethodInfo StopMethod = AudioUtil?.GetMethod("StopAllPreviewClips",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        private static bool _ownsPreview;

        public static bool Supported => PlayMethod != null && StopMethod != null;

        public static void Play(SoundClipSO sound)
        {
            if (sound == null || sound.audioClip == null || !Supported) return;
            Stop();
            PlayMethod.Invoke(null, new object[] { sound.audioClip, 0, false });
            _ownsPreview = true;
        }

        public static void Stop()
        {
            if (!_ownsPreview) return;
            StopMethod?.Invoke(null, null);
            _ownsPreview = false;
        }
    }
}
