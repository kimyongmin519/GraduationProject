using System;
using System.IO;
using System.Linq;
using Member.CHJ.Scripts.UI.Effects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Member.CHJ.Scripts.UI.Editor
{
    // 연출을 채우고 미리보는 인스펙터.
    [CustomEditor(typeof(UISequence))]
    public class UISequenceEditor : UnityEditor.Editor
    {
        private UISequence _sequence;
        private SerializedProperty _steps;
        private UISequencePreview _preview;
        private Button _playButton;
        private Button _stopButton;
        private Slider _timeSlider;
        private Button _applyButton;

        private void OnEnable()
        {
            _sequence = (UISequence)target;
            _steps = serializedObject.FindProperty("steps");
            _preview = new UISequencePreview(_sequence, UpdateButtons);
        }

        private void OnDisable() => _preview.Stop();

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new();
            if (IsInScene())
            {
                root.Add(CreatePreviewBar());
                root.Add(CreateList());
                if (PrefabUtility.GetCorrespondingObjectFromSource(_sequence) != null) root.Add(CreateApplyButton());
                root.TrackSerializedObjectValue(serializedObject, _ => _preview.Refresh());
                _preview.Refresh();
            }
            else
            {
                if (!Application.isPlaying) root.Add(new HelpBox("프리팹을 씬에 놓으면 미리볼 수 있습니다.", HelpBoxMessageType.Info));
                root.Add(CreateList());
            }
            return root;
        }

        private bool IsInScene() => !Application.isPlaying && !EditorUtility.IsPersistent(_sequence)
            && PrefabStageUtility.GetPrefabStage(_sequence.gameObject) == null;

        private VisualElement CreatePreviewBar()
        {
            _playButton = new Button(() =>
            {
                if (_preview.IsPlaying) _preview.Pause();
                else _preview.Play();
            });
            _stopButton = new Button(() => _preview.Stop()) { text = "원래대로" };
            _timeSlider = new Slider { showInputField = true, style = { flexGrow = 1 } };
            _timeSlider.RegisterValueChangedCallback(evt =>
            {
                _preview.Pause();
                _preview.Show(evt.newValue);
            });

            VisualElement bar = new() { style = { flexDirection = FlexDirection.Row, marginBottom = 4 } };
            bar.Add(_playButton);
            bar.Add(_stopButton);
            bar.Add(_timeSlider);
            return bar;
        }

        private ListView CreateList() => new()
        {
            bindingPath = _steps.propertyPath,
            virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
            reorderable = true,
            reorderMode = ListViewReorderMode.Animated,
            showBoundCollectionSize = false,
            showAddRemoveFooter = true,
            showBorder = true,
            overridingAddButtonBehavior = (_, button) => ShowAddMenu(button.worldBound)
        };

        private void ShowAddMenu(Rect position)
        {
            GenericMenu menu = new();
            foreach (Type type in UIEffectDrawer.Types)
            {
                menu.AddItem(new GUIContent(UIEffectDrawer.GetName(type)), false, () => AddStep(type));
            }
            menu.DropDown(position);
        }

        private void AddStep(Type type)
        {
            serializedObject.Update();
            SerializedProperty step = _steps.GetArrayElementAtIndex(_steps.arraySize++);
            step.FindPropertyRelative("effect").managedReferenceValue = Activator.CreateInstance(type);
            // 새 칸은 마지막 칸을 복사해서 만들어지므로 값을 비운다.
            step.FindPropertyRelative("withPrevious").boolValue = false;
            step.FindPropertyRelative("delay").floatValue = 0f;
            step.isExpanded = true;
            serializedObject.ApplyModifiedProperties();
        }

        private VisualElement CreateApplyButton()
        {
            string path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(_sequence);
            _applyButton = new Button(() =>
            {
                if (_sequence.Targets.Any(target => PrefabUtility.GetCorrespondingObjectFromSourceAtPath(target, path) == null))
                {
                    EditorUtility.DisplayDialog("반영할 수 없음", "프리팹에 없는 오브젝트를 대상으로 넣은 칸이 있습니다.\n맨 위 오브젝트의 Overrides → Apply All로 함께 반영해 주세요.", "확인");
                    return;
                }
                PrefabUtility.ApplyObjectOverride(_sequence, path, InteractionMode.UserAction);
                serializedObject.Update();
                UpdateButtons();
            });
            _applyButton.text = $"프리팹에 반영 ({Path.GetFileNameWithoutExtension(path)})";
            return _applyButton;
        }

        private void UpdateButtons()
        {
            _playButton.text = _preview.IsPlaying ? "멈춤" : "재생";
            _stopButton.SetEnabled(_preview.IsShowing);
            // 길이보다 값을 먼저 넣어야 막대가 잘리면서 알림을 보내지 않는다.
            _timeSlider.SetValueWithoutNotify(_preview.CurrentTime);
            _timeSlider.highValue = _sequence.Duration;
            _timeSlider.SetEnabled(_sequence.Duration > 0f);
            _applyButton?.SetEnabled(IsChanged());
        }

        // steps.prefabOverride는 이펙트 안의 값을 보지 않아서 하나씩 확인한다.
        private bool IsChanged()
        {
            SerializedProperty property = serializedObject.GetIterator();
            while (property.NextVisible(true))
            {
                if (property.prefabOverride) return true;
            }
            return false;
        }
    }
}
