using System;
using System.Linq;
using System.Reflection;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(CameraFeedbackSO))]
    public class CameraFeedbackSOEditor : UnityEditor.Editor
    {
        private SerializedProperty _steps;
        private Type[] _stepTypes;

        private void OnEnable()
        {
            _steps = serializedObject.FindProperty("steps");
            _stepTypes = TypeCache.GetTypesDerivedFrom<CameraFeedbackStep>()
                .Where(type => !type.IsAbstract && !type.ContainsGenericParameters
                    && type.GetConstructor(Type.EmptyTypes) != null
                    && Attribute.IsDefined(type, typeof(SerializableAttribute)))
                .OrderBy(GetMenuPath).ToArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script", "steps");
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("효과 단계", EditorStyles.boldLabel);

            for (int i = 0; i < _steps.arraySize; i++)
            {
                bool changedOrder = false;
                SerializedProperty step = _steps.GetArrayElementAtIndex(i);
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.LabelField($"{i + 1}. {GetStepName(step)}", EditorStyles.boldLabel);
                        using (new EditorGUI.DisabledScope(i == 0))
                        {
                            if (GUILayout.Button("↑", GUILayout.Width(28)))
                            {
                                _steps.MoveArrayElement(i, i - 1);
                                changedOrder = true;
                            }
                        }
                        using (new EditorGUI.DisabledScope(i == _steps.arraySize - 1))
                        {
                            if (GUILayout.Button("↓", GUILayout.Width(28)))
                            {
                                _steps.MoveArrayElement(i, i + 1);
                                changedOrder = true;
                            }
                        }
                        if (GUILayout.Button("삭제", GUILayout.Width(45)))
                        {
                            _steps.DeleteArrayElementAtIndex(i);
                            changedOrder = true;
                        }
                    }
                    if (!changedOrder)
                        EditorGUILayout.PropertyField(step, new GUIContent("설정"), true);
                }
                if (changedOrder) break;
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("효과 추가 ▼"))
            {
                var menu = new GenericMenu();
                foreach (Type type in _stepTypes)
                    menu.AddItem(new GUIContent(GetMenuPath(type)), false, () => AddStep(type));
                menu.ShowAsContext();
            }
            serializedObject.ApplyModifiedProperties();
        }

        private void AddStep(Type type)
        {
            serializedObject.Update();
            int index = _steps.arraySize;
            _steps.arraySize++;
            SerializedProperty property = _steps.GetArrayElementAtIndex(index);
            property.managedReferenceValue = Activator.CreateInstance(type);
            property.isExpanded = true;
            serializedObject.ApplyModifiedProperties();
        }

        private static string GetStepName(SerializedProperty step)
        {
            if (step.managedReferenceValue == null) return "비어 있는 단계";
            return GetMenuPath(step.managedReferenceValue.GetType()).Split('/').Last();
        }

        private static string GetMenuPath(Type type) =>
            type.GetCustomAttribute<CameraFeedbackMenuAttribute>()?.Path
            ?? ObjectNames.NicifyVariableName(type.Name);
    }
}
