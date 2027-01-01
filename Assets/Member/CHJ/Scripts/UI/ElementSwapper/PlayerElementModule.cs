using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.PJM.Scripts.Actor;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.ElementSwapper
{
    // 플레이어에 붙인다. 원소 교체 화면에 지금 원소를 알려주고 바꾼다.
    public class PlayerElementModule : MonoBehaviour, IModule, IAfterInitModule, IElementModel
    {
        [SerializeField, Tooltip("ElementSwapperUI와 같은 채널")] private GameEventChannelSO playerChannel;

        private ElementModule _element;

        public ElementDataSO Current => _element.selectedElement;

        public void Initialize(ModuleOwner owner) => _element = owner.GetModule<ElementModule>();
        public void AfterInit() => playerChannel.AddListener<ElementRequestEvent>(HandleRequest);
        private void OnDestroy() => playerChannel.RemoveListener<ElementRequestEvent>(HandleRequest);

        public void Select(ElementDataSO element) => _element.SelectElement(element);

        private void HandleRequest(ElementRequestEvent evt) => evt.Provide(this);
    }
}
