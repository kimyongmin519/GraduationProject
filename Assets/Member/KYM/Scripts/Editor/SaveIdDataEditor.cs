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
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (FindSaveIds().Any(other => other != asset && (other.Id == asset.Id
                    || !string.IsNullOrEmpty(asset.SaveKey) && other.SaveKey == asset.SaveKey
                    || other.LegacyId == asset.LegacyId)))
                {
                    EditorGUILayout.HelpBox("같은 저장 식별자를 사용하는 에셋이 있습니다. 복제한 에셋에서만 새 ID를 발급하세요.", MessageType.Warning);
                    if (GUILayout.Button("중복 ID 재발급") && EditorUtility.DisplayDialog(
                        "저장 ID 재발급", "선택한 에셋은 이전 ID로 저장된 데이터를 더 이상 읽지 않습니다.", "재발급", "취소"))
                    {
                        AssignNextId(asset);
                        AssetDatabase.SaveAssetIfDirty(asset);
                    }
                }

                if (GUILayout.Button("전체 ID 재정렬 (기존 저장 유지)"))
                    ReorderAllIds();
            }
        }

        [MenuItem("Tools/KYM/Save/전체 ID 재정렬")]
        private static void ReorderAllIds()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            SaveIdDataSO[] assets = FindSaveIds().OrderBy(asset => asset.Id)
                .ThenBy(asset => AssetDatabase.GetAssetPath(asset), System.StringComparer.Ordinal).ToArray();
            if (assets.Length == 0) return;

            if (assets.GroupBy(asset => asset.LegacyId).Any(group => group.Count() > 1)
                || assets.Where(asset => !string.IsNullOrEmpty(asset.SaveKey))
                    .GroupBy(asset => asset.SaveKey).Any(group => group.Count() > 1))
            {
                EditorUtility.DisplayDialog("저장 ID 중복", "기존 저장 대상이 중복되어 구분할 수 없습니다. 복제한 에셋의 중복 ID를 먼저 재발급하세요.", "확인");
                return;
            }

            for (int i = 0; i < assets.Length; i++)
            {
                var data = new SerializedObject(assets[i]);
                if (string.IsNullOrEmpty(assets[i].SaveKey))
                    data.FindProperty("saveKey").stringValue = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(assets[i]));
                data.FindProperty("legacyId").intValue = assets[i].LegacyId;
                data.FindProperty(IdProperty).intValue = i;
                data.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(assets[i]);
            }

            Debug.Log($"저장 ID {assets.Length}개를 0부터 재정렬했습니다. 고정 저장 키와 기존 ID를 보존했습니다.");
        }

        [MenuItem("Tools/KYM/Save/전체 ID 재정렬", true)]
        private static bool CanReorderAllIds() => !EditorApplication.isPlayingOrWillChangePlaymode;

        private static void AssignNextId(SaveIdDataSO asset)
        {
            int nextId = FindSaveIds().Select(existing => System.Math.Max(existing.Id, existing.LegacyId)).DefaultIfEmpty(-1).Max() + 1;
            var data = new SerializedObject(asset);
            data.FindProperty(IdProperty).intValue = nextId;
            data.FindProperty("legacyId").intValue = nextId;
            data.FindProperty("saveKey").stringValue = System.Guid.NewGuid().ToString("N");
            data.ApplyModifiedProperties();
        }

        private static SaveIdDataSO[] FindSaveIds() =>
            AssetDatabase.FindAssets("t:SaveIdDataSO", new[] { "Assets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<SaveIdDataSO>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToArray();
    }
}
