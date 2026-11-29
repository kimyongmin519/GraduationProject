using UnityEngine;

namespace Member.KYM.Scripts.UI.Buttons
{
    public enum TitleButtonType { Start, Settings, Exit }

    public class TitleButton : AnimatedButton
    {
        [field: SerializeField] public TitleButtonType ButtonType { get; private set; }
    }
}
