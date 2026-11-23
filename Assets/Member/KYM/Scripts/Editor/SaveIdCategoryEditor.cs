using System.Linq;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(SaveIdCategorySO))]
    public class SaveIdCategoryEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("모든 SaveId 수집"))
                    CollectSaveIds((SaveIdCategorySO)target);
            }
        }

        internal static void RefreshAllCatalogs()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:SaveIdCategorySO", new[] { "Assets" }))
                CollectSaveIds(AssetDatabase.LoadAssetAtPath<SaveIdCategorySO>(AssetDatabase.GUIDToAssetPath(guid)));
        }

        private static void CollectSaveIds(SaveIdCategorySO catalog)
        {
            SaveIdDataSO[] ids = SaveIdDataEditor.FindSaveIds().OrderBy(id => id.Id).ToArray();
            var data = new SerializedObject(catalog);
            SerializedProperty saveIds = data.FindProperty("saveIds");
            saveIds.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
                saveIds.GetArrayElementAtIndex(i).objectReferenceValue = ids[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(catalog);
        }
    }
}
