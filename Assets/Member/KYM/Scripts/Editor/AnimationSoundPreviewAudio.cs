using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GGMLib.SoundSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    // Unity의 에디터 미리듣기 API에 대한 버전 의존성을 이 파일에 한정한다.
    [InitializeOnLoad]
    internal static class AnimationSoundPreviewAudio
    {
        private static readonly Type AudioUtil = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
        private static readonly MethodInfo PlayMethod = AudioUtil?.GetMethod("PlayPreviewClip",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null,
            new[] { typeof(AudioClip), typeof(int), typeof(bool) }, null);
        private static readonly MethodInfo StopMethod = AudioUtil?.GetMethod("StopAllPreviewClips",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        private static bool _ownsPreview;
        private static readonly Dictionary<(AudioClip Clip, float Volume, float Pitch), AudioClip> PreviewClips = new();
        private static readonly Dictionary<SoundClipSO, Queue<float>> PreparedPitches = new();
        private static string _previewFolder;

        static AnimationSoundPreviewAudio()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Dispose;
            EditorApplication.quitting += Dispose;
        }

        public static bool Supported => PlayMethod != null && StopMethod != null;

        public static void Prepare(IEnumerable<SoundClipSO> sounds)
        {
            PreparedPitches.Clear();
            foreach (SoundClipSO sound in sounds)
            {
                if (sound == null) continue;
                foreach (SoundClipSO option in sound.GetPlaybackOptions())
                {
                    if (option.audioClip != null && option.volume > 0f)
                    {
                        float pitch = GetPitch(option);
                        GetPreviewClip(option.audioClip, Mathf.Clamp01(option.volume), pitch);
                        if (!PreparedPitches.TryGetValue(option, out Queue<float> pitches))
                            PreparedPitches.Add(option, pitches = new Queue<float>());
                        pitches.Enqueue(pitch);
                    }
                }
            }
        }

        public static void Play(SoundClipSO sound)
        {
            sound = sound?.GetPlaybackData();
            if (sound == null || sound.audioClip == null || !Supported) return;
            float volume = Mathf.Clamp01(sound.volume);
            if (volume <= 0f) return;
            float pitch = PreparedPitches.TryGetValue(sound, out Queue<float> pitches) && pitches.Count > 0
                ? pitches.Dequeue() : GetPitch(sound);
            AudioClip clip = GetPreviewClip(sound.audioClip, volume, pitch);
            if (clip == null) return;
            PlayMethod.Invoke(null, new object[] { clip, 0, false });
            _ownsPreview = true;
        }

        private static float GetPitch(SoundClipSO sound)
        {
            float pitch = sound.pitch;
            if (sound.randomizePitch)
                pitch += UnityEngine.Random.Range(-sound.randomPitchModifier, sound.randomPitchModifier);
            return Mathf.Clamp(pitch, 0.01f, 3f);
        }

        private static AudioClip GetPreviewClip(AudioClip original, float volume, float pitch)
        {
            if (volume == 1f && pitch == 1f) return original;
            var key = (original, volume, pitch);
            if (PreviewClips.TryGetValue(key, out AudioClip cached)) return cached;

            var samples = new float[original.samples * original.channels];
            if (!original.GetData(samples, 0))
            {
                Debug.LogWarning($"'{original.name}'의 볼륨·피치 미리듣기는 오디오 Import Settings의 Load Type을 Decompress On Load로 설정해야 합니다.", original);
                return null;
            }
            if (string.IsNullOrEmpty(_previewFolder))
            {
                string guid = AssetDatabase.CreateFolder("Assets/Member/KYM/Scripts/Editor", "AudioPreviewCache_" + Guid.NewGuid().ToString("N"));
                _previewFolder = AssetDatabase.GUIDToAssetPath(guid);
            }
            string path = _previewFolder + "/" + Guid.NewGuid().ToString("N") + ".wav";
            WriteWave(path, original, samples, volume, pitch);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            settings.preloadAudioData = true;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = false;
            importer.SaveAndReimport();
            AudioClip preview = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            PreviewClips.Add(key, preview);
            return preview;
        }

        private static void WriteWave(string path, AudioClip original, float[] samples, float volume, float pitch)
        {
            int frameCount = Mathf.Max(1, Mathf.CeilToInt(original.samples / pitch));
            int dataSize = frameCount * original.channels * sizeof(short);
            using var writer = new BinaryWriter(File.Create(path));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)original.channels);
            writer.Write(original.frequency);
            writer.Write(original.frequency * original.channels * sizeof(short));
            writer.Write((short)(original.channels * sizeof(short)));
            writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);
            for (int frame = 0; frame < frameCount; frame++)
            {
                float position = Mathf.Min(frame * pitch, original.samples - 1);
                int first = Mathf.FloorToInt(position);
                int next = Mathf.Min(first + 1, original.samples - 1);
                for (int channel = 0; channel < original.channels; channel++)
                {
                    float sample = Mathf.Lerp(samples[first * original.channels + channel],
                        samples[next * original.channels + channel], position - first);
                    writer.Write((short)Mathf.RoundToInt(Mathf.Clamp(sample * volume, -1f, 1f) * short.MaxValue));
                }
            }
        }

        public static void Stop()
        {
            if (_ownsPreview) StopMethod?.Invoke(null, null);
            _ownsPreview = false;
            PreparedPitches.Clear();
        }

        public static void Dispose()
        {
            Stop();
            PreviewClips.Clear();
            if (!string.IsNullOrEmpty(_previewFolder)) AssetDatabase.DeleteAsset(_previewFolder);
            _previewFolder = null;
        }
    }
}
