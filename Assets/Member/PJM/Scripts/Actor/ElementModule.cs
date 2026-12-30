using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    public class ElementModule : MonoBehaviour, IModule
    {
        public ElementDataSO selectedElement;
        
        public event System.Action<ElementDataSO> ElementChanged;

        public void Initialize(ModuleOwner owner) { }

        public void SelectElement(ElementDataSO element)
        {
            if (element == null || selectedElement == element) return;
            selectedElement = element;
            ElementChanged?.Invoke(element);
        }
    }
}
