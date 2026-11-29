using System.Linq;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(ItemTableSO))]
    public class ItemTableEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("모든 아이템 수집 · 저장 키 갱신"))
                    CollectItems((ItemTableSO)target);
            }
        }

        public static void CollectItems(ItemTableSO table)
        {
            AbstractItemDataSO[] items = AssetDatabase.FindAssets("t:AbstractItemDataSO", new[] { "Assets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<AbstractItemDataSO>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(item => item != null)
                .OrderBy(item => AssetDatabase.GetAssetPath(item), System.StringComparer.Ordinal).ToArray();

            var data = new SerializedObject(table);
            SerializedProperty assets = data.FindProperty("<AssetList>k__BackingField");
            SerializedProperty entries = data.FindProperty("saveEntries");
            assets.arraySize = entries.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
            {
                assets.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("Key").stringValue = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(items[i]));
                entry.FindPropertyRelative("ItemData").objectReferenceValue = items[i];
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(table);
        }
    }
}
