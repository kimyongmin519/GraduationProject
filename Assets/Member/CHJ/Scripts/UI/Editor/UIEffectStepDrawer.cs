using Member.CHJ.Scripts.UI.Effects;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Member.CHJ.Scripts.UI.Editor
{
    // 연출의 한 칸. 제목에 이펙트와 대상, 시간을 쓰고 잘못 채웠으면 경고한다.
    [CustomPropertyDrawer(typeof(UIEffectStep))]
    public class UIEffectStepDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new();
            Foldout foldout = new() { bindingPath = property.propertyPath };
            foldout.Add(new PropertyField(property.FindPropertyRelative("effect")));
            foldout.Add(new PropertyField(property.FindPropertyRelative("withPrevious")));
            foldout.Add(new PropertyField(property.FindPropertyRelative("delay")));
            HelpBox warning = new("", HelpBoxMessageType.Warning);
            root.Add(foldout);
            root.Add(warning);

            var sequence = (UISequence)property.serializedObject.targetObject;
            int index = int.Parse(property.propertyPath.Split('[', ']')[^2]); // "steps.Array.data[2]"에서 2
            // 앞 칸의 시간이 바뀌면 이 칸의 시간도 바뀌어서 전체를 지켜본다.
            root.TrackSerializedObjectValue(property.serializedObject, _ => Refresh());
            Refresh();
            return root;

            void Refresh()
            {
                if (index >= sequence.Steps.Count) return; // 방금 지운 칸
                string problem = sequence.Steps[index].GetProblem();
                foldout.text = GetTitle(sequence, index);
                warning.text = problem;
                warning.style.display = problem == null ? DisplayStyle.None : DisplayStyle.Flex;
            }
        }

        private static string GetTitle(UISequence sequence, int index)
        {
            UIEffectStep step = sequence.Steps[index];
            if (step.effect == null) return "(이펙트 없음)";

            string name = UIEffectDrawer.GetName(step.effect.GetType());
            if (step.effect.Target != null) name += $" · {step.effect.Target.name}";
            if (step.GetProblem() != null) return name;

            (float start, float end) = sequence.GetTimes()[index];
            return start == end ? $"{name}  ({start:0.##}초)" : $"{name}  ({start:0.##} ~ {end:0.##}초)";
        }
    }
}
