using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.Agents;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [Serializable]
    internal class AnimationSoundMarker
    {
        public float time;
        public SoundClipSO sound;
    }

    internal static class AnimationSoundEventUtility
    {
        public static bool CanEdit(AnimationClip clip)
        {
            string path = AssetDatabase.GetAssetPath(clip);
            return clip != null && path.StartsWith("Assets/", StringComparison.Ordinal)
                && Path.GetExtension(path).Equals(".anim", StringComparison.OrdinalIgnoreCase)
                && !AssetDatabase.IsSubAsset(clip) && AssetDatabase.IsOpenForEdit(clip);
        }

        public static List<AnimationSoundMarker> Read(AnimationClip clip) =>
            AnimationUtility.GetAnimationEvents(clip)
                .Where(e => e.functionName == AnimationSoundModule.EventFunctionName)
                .OrderBy(e => e.time)
                .Select(e => new AnimationSoundMarker { time = e.time, sound = e.objectReferenceParameter as SoundClipSO })
                .ToList();

        public static void Save(AnimationClip clip, IReadOnlyList<AnimationSoundMarker> markers)
        {
            if (!CanEdit(clip)) throw new InvalidOperationException("편집 가능한 .anim 에셋을 선택해 주세요.");
            foreach (AnimationSoundMarker marker in markers)
            {
                if (marker.sound == null || marker.sound.audioClip == null)
                    throw new InvalidOperationException("모든 마커에 AudioClip이 연결된 SoundClipSO를 넣어 주세요.");
                if (marker.sound.loop)
                    throw new InvalidOperationException("이 편집기는 단발 효과음용입니다. Loop가 꺼진 SoundClipSO를 사용해 주세요.");
                if (float.IsNaN(marker.time) || float.IsInfinity(marker.time)
                    || marker.time < 0f || marker.time > clip.length)
                    throw new InvalidOperationException("마커 시간은 클립의 재생 범위 안이어야 합니다.");
            }

            var events = AnimationUtility.GetAnimationEvents(clip)
                .Where(e => e.functionName != AnimationSoundModule.EventFunctionName).ToList();
            events.AddRange(markers.Select(marker => new AnimationEvent
            {
                time = marker.time,
                functionName = AnimationSoundModule.EventFunctionName,
                objectReferenceParameter = marker.sound,
                messageOptions = SendMessageOptions.RequireReceiver
            }));
            Undo.RegisterCompleteObjectUndo(clip, "애니메이션 사운드 저장");
            AnimationUtility.SetAnimationEvents(clip, events.OrderBy(e => e.time).ToArray());
            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssetIfDirty(clip);
        }
    }
}
