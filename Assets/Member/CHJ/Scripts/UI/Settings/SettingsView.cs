using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 설정 화면의 요소를 들고 있다. 줄 하나를 늘 골라 두고 그 줄의 설명을 보여준다.
    public class SettingsView : UIView
    {
        [field: SerializeField] public VolumeBar Master { get; private set; }
        [field: SerializeField] public VolumeBar Sfx { get; private set; }
        [field: SerializeField] public VolumeBar Bgm { get; private set; }
        [field: SerializeField] public ResolutionDropdown Resolution { get; private set; }
        [field: SerializeField] public Button CloseButton { get; private set; }

        [Header("줄")]
        [SerializeField, Tooltip("위에서부터. 해상도가 마지막")] private SettingsRow[] rows;
        [SerializeField, Tooltip("줄 사이의 선. 고른 줄과 닿으면 숨는다")] private GameObject[] separators;
        [SerializeField] private TMP_Text description;
        [SerializeField, Tooltip("목록이 펼쳐지면 뒤집힌다")] private Transform arrow;

        private void Awake()
        {
            foreach (SettingsRow row in rows) row.Pointed += Select;
            Resolution.Toggled += HandleResolutionToggled;
        }

        public void SetResolutions(IEnumerable<string> names, int selected)
        {
            Resolution.ClearOptions();
            Resolution.AddOptions(names.ToList());
            Resolution.SetValueWithoutNotify(selected);
        }

        public void SelectFirst() => Select(rows[0]);

        public override void Hide()
        {
            Resolution.Hide(); // 펼친 목록은 따로 클릭을 받아서 먼저 접음
            base.Hide();
        }

        private void Select(SettingsRow selected)
        {
            foreach (SettingsRow row in rows) row.SetSelected(row == selected);
            for (int i = 0; i < separators.Length; i++) separators[i].SetActive(rows[i] != selected && rows[i + 1] != selected);
            description.text = selected.Description;
        }

        // 펼친 목록이 설명 자리를 덮는다.
        private void HandleResolutionToggled(bool isOpen)
        {
            if (isOpen) Select(rows[^1]);
            arrow.localRotation = Quaternion.Euler(0f, 0f, isOpen ? 180f : 0f);
            description.enabled = !isOpen;
        }
    }
}
