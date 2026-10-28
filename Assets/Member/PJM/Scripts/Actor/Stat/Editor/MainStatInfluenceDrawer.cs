using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.Editor
{
    [CustomPropertyDrawer(typeof(MainStatInfluence))]
    public class MainStatInfluenceDrawer : PropertyDrawer
    {
        private const float GraphHeight = 110f;
        private const float Gap = 4f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float line = EditorGUIUtility.singleLineHeight;
            if (!property.isExpanded)
                return line;

            return line * 4f + EditorGUI.GetPropertyHeight(property.FindPropertyRelative("softCaps"), true)
                + GraphHeight + Gap * 5f;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            float line = EditorGUIUtility.singleLineHeight;
            var row = new Rect(position.x, position.y, position.width, line);
            property.isExpanded = EditorGUI.Foldout(row, property.isExpanded, label, true);
            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                row.y += line + Gap;
                EditorGUI.PropertyField(row, property.FindPropertyRelative("mainStat"));
                row.y += line + Gap;
                SerializedProperty caps = property.FindPropertyRelative("softCaps");
                row.height = EditorGUI.GetPropertyHeight(caps, true);
                EditorGUI.PropertyField(row, caps, true);
                row.y += row.height + Gap;
                row.height = line;

                var points = new List<SoftCap>();
                for (int i = 0; i < caps.arraySize; ++i)
                {
                    SerializedProperty item = caps.GetArrayElementAtIndex(i);
                    points.Add(new SoftCap
                    {
                        step = item.FindPropertyRelative("step").intValue,
                        ratio = item.FindPropertyRelative("ratio").floatValue
                    });
                }

                AnimationCurve curve = SoftCapUtility.CreateRatioCurve(points);
                float end = curve.length > 0 ? Mathf.Max(2f, curve[curve.length - 1].time) : 100f;
                float peak = 1f;
                foreach (Keyframe key in curve.keys)
                    peak = Mathf.Max(peak, key.value);

                row.height = GraphHeight;
                using (new EditorGUI.DisabledScope(true))
                    EditorGUI.CurveField(row, GUIContent.none, curve, Color.green,
                        new Rect(1f, 0f, end - 1f, peak * 1.1f));

                row.height = line;
                EditorGUI.indentLevel--;
            }
            EditorGUI.EndProperty();
        }
    }
}
