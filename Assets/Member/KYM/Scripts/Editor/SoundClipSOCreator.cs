using System.Collections.Generic;
using System.IO;
using System.Linq;
using GGMLib.SoundSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    internal static class SoundClipSOCreator
    {
        private const string MenuPath = "Tools/KYM/선택한 AudioClip으로 SoundClipSO 생성";

        [MenuItem(MenuPath)]
        private static void CreateSoundClips()
        {
            var created = new List<Object>();
            foreach (AudioClip clip in GetSelectedClips())
            {
                string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(clip)).Replace('\\', '/');
                string fileName = string.Concat(clip.name.Split(Path.GetInvalidFileNameChars())) + " sound.asset";
                string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + fileName);
                SoundClipSO sound = ScriptableObject.CreateInstance<SoundClipSO>();
                sound.audioClip = clip;
                AssetDatabase.CreateAsset(sound, path);
                created.Add(sound);
            }
            AssetDatabase.SaveAssets();
            Selection.objects = created.ToArray();
            if (created.Count > 0) EditorGUIUtility.PingObject(created[0]);
        }

        [MenuItem(MenuPath, true)]
        private static bool CanCreateSoundClips()
            => !EditorApplication.isPlayingOrWillChangePlaymode && GetSelectedClips().Any();

        private static IEnumerable<AudioClip> GetSelectedClips()
            => Selection.GetFiltered<AudioClip>(SelectionMode.Assets)
                .Where(clip => AssetDatabase.GetAssetPath(clip).StartsWith("Assets/"));
    }
}
