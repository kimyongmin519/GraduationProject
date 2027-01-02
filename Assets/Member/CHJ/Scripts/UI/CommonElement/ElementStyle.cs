using Member.PJM.Scripts.Actor;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 원소마다 정해 둔 색. HUD와 원소 교체가 함께 쓴다.
    public static class ElementStyle
    {
        public static Color GetColor(ElementType type) => type switch
        {
            ElementType.Botano => new Color32(79, 138, 72, 255),
            ElementType.Hydro => new Color32(60, 112, 174, 255),
            ElementType.Pyro => new Color32(192, 83, 47, 255),
            ElementType.Electro => new Color32(117, 88, 180, 255),
            ElementType.Cryo => new Color32(104, 166, 194, 255),
            ElementType.Geo => new Color32(125, 119, 130, 255),
            ElementType.Anemo => new Color32(70, 145, 128, 255),
            _ => Color.gray
        };
    }
}
