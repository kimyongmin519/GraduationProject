using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Member.CHJ.Scripts.UI.Effects;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Member.CHJ.Scripts.UI.Editor
{
    // 이펙트를 고르는 메뉴와, 고른 이펙트의 칸을 보여준다.
    [CustomPropertyDrawer(typeof(AbstractUIEffect), true)]
    public class UIEffectDrawer : PropertyDrawer
    {
        // 메뉴에 나오는 이펙트. 언제나 이름 순서로 나온다.
        public static readonly List<Type> Types = TypeCache.GetTypesDerivedFrom<AbstractUIEffect>()
            .Where(type => !type.IsAbstract).OrderBy(GetName, StringComparer.Ordinal).ToList();
        private static readonly List<string> Names = Types.ConvertAll(GetName);

        public static string GetName(Type type) => type.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? type.Name;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new();
            DropdownField menu = new("Effect", Names, -1);
            VisualElement fields = new() { style = { paddingLeft = 15 } };
            int shown = -1;
            menu.AddToClassList(DropdownField.alignedFieldUssClassName); // 다른 칸과 줄 맞춤
            root.Add(menu);
            root.Add(fields);

            menu.RegisterValueChangedCallback(_ =>
            {
                property.managedReferenceValue = Activator.CreateInstance(Types[menu.index]);
                property.serializedObject.ApplyModifiedProperties();
                Refresh();
            });
            root.TrackPropertyValue(property, _ => Refresh()); // Ctrl+Z로 이펙트가 바뀔 때
            Refresh();
            return root;

            void Refresh()
            {
                int index = Types.IndexOf(property.managedReferenceValue?.GetType());
                if (index == shown) return;
                shown = index;
                menu.SetValueWithoutNotify(index < 0 ? null : Names[index]);
                ShowFields(fields, property);
            }
        }

        private static void ShowFields(VisualElement fields, SerializedProperty property)
        {
            fields.Clear();
            SerializedProperty child = property.Copy();
            SerializedProperty end = property.GetEndProperty();
            for (bool isFirst = true; child.NextVisible(isFirst) && !SerializedProperty.EqualContents(child, end); isFirst = false)
            {
                fields.Add(new PropertyField(child.Copy()));
            }
            fields.Bind(property.serializedObject);
        }
    }
}
