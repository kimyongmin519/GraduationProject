using System;
using System.ComponentModel;
using TMPro;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 차례가 되면 글자를 바꾼다.
    [Serializable, DisplayName("글자 변경")]
    public class TextEffect : AbstractUIEffect
    {
        [SerializeField] private TMP_Text target;
        [SerializeField] private string text;

        private string _before;
        private bool _isChanged;

        public override bool IsInstant => true;
        public override UnityEngine.Component Target => target;

        public override void Begin(bool fromCurrent) => Restore();

        protected override void Apply(float progress)
        {
            if (_isChanged || progress <= 0f) return;
            _isChanged = true;
            _before = target.text;
            target.text = text;
        }

        public override void Restore()
        {
            // 그사이 코드가 바꾼 글자는 그대로 둔다.
            if (_isChanged && target.text == text) target.text = _before;
            _isChanged = false;
        }
    }
}
