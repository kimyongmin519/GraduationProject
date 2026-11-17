using System.IO;
using System.Linq;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(SaveIdDataSO))]
    public class SaveIdDataEditor : UnityEditor.Editor
    {
        private const string IdProperty = "<Id>k__BackingField";
        private const string DefaultFolder = "Assets/Member/KYM/03.GameModules/System/SaveId";

        [MenuItem("Assets/Create/KymSO/System/Save id", false, 0)]
        private static void CreateSaveId()
        {
            var asset = CreateInstance<SaveIdDataSO>();
            AssignNextId(asset);

            string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (!string.IsNullOrEmpty(folder) && !AssetDatabase.IsValidFolder(folder))
                folder = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(folder) || (folder != "Assets" && !folder.StartsWith("Assets/")))
                folder = DefaultFolder;

            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/Save id.asset");
            AssetDatabase.CreateAsset(asset, path);
            ProjectWindowUtil.ShowCreatedAsset(asset);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty(IdProperty));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));
            serializedObject.ApplyModifiedProperties();

            var asset = (SaveIdDataSO)target;
            if (!FindSaveIds().Any(other => other != asset && other.Id == asset.Id)) return;

            EditorGUILayout.HelpBox("같은 ID를 사용하는 저장 ID 에셋이 있습니다. 복제한 에셋에서만 새 ID를 발급하세요.", MessageType.Warning);
            if (!GUILayout.Button("중복 ID 재발급")) return;
            if (!EditorUtility.DisplayDialog("저장 ID 재발급", "선택한 에셋은 이전 ID로 저장된 데이터를 더 이상 읽지 않습니다.", "재발급", "취소"))
                return;

            AssignNextId(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }

        private static void AssignNextId(SaveIdDataSO asset)
        {
            int nextId = FindSaveIds().Select(existing => existing.Id).DefaultIfEmpty(-1).Max() + 1;
            var data = new SerializedObject(asset);
            data.FindProperty(IdProperty).intValue = nextId;
            data.ApplyModifiedProperties();
        }

        private static SaveIdDataSO[] FindSaveIds() =>
            AssetDatabase.FindAssets("t:SaveIdDataSO", new[] { "Assets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<SaveIdDataSO>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToArray();
    }
}
