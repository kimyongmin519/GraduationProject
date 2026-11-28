using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Managers;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(SaveDataManager))]
    public class SaveDataManagerEditor : UnityEditor.Editor
    {
        private SaveCategoryEnum _selectedCategory = SaveCategoryEnum.BossProgress;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            _selectedCategory = (SaveCategoryEnum)EditorGUILayout.EnumPopup("초기화할 카테고리", _selectedCategory);

            bool unavailable = EditorApplication.isPlayingOrWillChangePlaymode && !Application.isPlaying
                || Application.isPlaying && (EditorUtility.IsPersistent(target) || SceneLoadManager.Instance?.IsLoading == true);

            using (new EditorGUI.DisabledScope(unavailable))
            {
                var manager = (SaveDataManager)target;
                if (GUILayout.Button("선택 카테고리 초기화"))
                    manager.ResetProgress(_selectedCategory);

                if (GUILayout.Button("튜토리얼 제외 진행 데이터 초기화"))
                    manager.ResetProgressExceptTutorial();

                if (GUILayout.Button("진행 데이터 전체 초기화"))
                    manager.ClearPrefData();
            }
        }
    }
}
