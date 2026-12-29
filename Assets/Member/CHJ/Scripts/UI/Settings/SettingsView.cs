using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 설정 화면의 요소를 들고 있다.
    public class SettingsView : UIView
    {
        [field: SerializeField] public Slider Master { get; private set; }
        [field: SerializeField] public Slider Sfx { get; private set; }
        [field: SerializeField] public Slider Bgm { get; private set; }
        [field: SerializeField] public TMP_Dropdown Resolution { get; private set; }
        [field: SerializeField] public Button CloseButton { get; private set; }

        public void SetResolutions(IEnumerable<string> names, int selected)
        {
            Resolution.ClearOptions();
            Resolution.AddOptions(names.ToList());
            Resolution.SetValueWithoutNotify(selected);
        }

        public override void Hide()
        {
            Resolution.Hide(); // 펼친 목록은 따로 클릭을 받아서 먼저 접음
            base.Hide();
        }
    }
}
