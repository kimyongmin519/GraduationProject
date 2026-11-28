using Member.KYM.Scripts.CoreSystem.SoundSystem;
using UnityEditor;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(RandomSoundClipSO))]
    public class RandomSoundClipEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("clips"));
            EditorGUILayout.HelpBox("등록된 단일 SoundClipSO 중 하나를 랜덤 재생합니다. 볼륨·피치·3D 설정은 선택된 SO를 따릅니다. 랜덤 SO를 중첩해서 넣으면 제외됩니다.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
