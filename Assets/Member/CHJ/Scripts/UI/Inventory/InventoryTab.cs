using Member.CHJ.Scripts.UI.CommonElement;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 벤 탭 하나. 켜진 탭만 밝다.
    public class InventoryTab : MonoBehaviour
    {
        private static readonly Color On = new Color32(87, 80, 96, 255);
        private static readonly Color Off = new Color32(27, 24, 32, 255);
        private static readonly Color OnLine = new Color32(143, 134, 133, 255);
        private static readonly Color OffLine = new Color32(90, 82, 96, 255);

        [field: SerializeField] public Button Button { get; private set; }
        [SerializeField] private Plate plate;
        [SerializeField] private Image icon;
        [SerializeField, Range(0f, 1f), Tooltip("꺼진 탭에서 아이콘의 투명도")] private float offAlpha = 0.45f;

        public void SetSelected(bool isOn)
        {
            plate.color = isOn ? On : Off;
            plate.SetTopLine(isOn ? OnLine : OffLine);
            icon.color = new Color(1f, 1f, 1f, isOn ? 1f : offAlpha);
        }
    }
}
