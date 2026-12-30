using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    public enum ElementType
    {
        Botano, 
        Hydro, 
        Pyro, 
        Electro, 
        Cryo, 
        Geo, 
        Anemo
    }
    
    [CreateAssetMenu(fileName = "Element Data", menuName = "PJM/Actor/Element Data", order = 0)]
    public class ElementDataSO : ScriptableObject
    {
        public string displayName;
        public Sprite icon;
        public ElementType type;
        [TextArea] public string discription;
    }
}