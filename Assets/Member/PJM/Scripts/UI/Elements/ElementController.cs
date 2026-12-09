using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.PJM.Scripts.Actor;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Elements
{
    public sealed class ElementController : MonoBehaviour, IModule
    {
        [SerializeField] private GameEventChannelSO elementChannel;
        private ElementModule _elementModule;
        private bool _listening;

        public void Initialize(ModuleOwner owner)
        {
            Unsubscribe();
            _elementModule = owner.GetModule<ElementModule>();
            if (_elementModule == null || elementChannel == null)
                Debug.LogError("원소 모듈 또는 이벤트 채널이 연결되지 않았습니다.", this);
            Subscribe();
        }

        private void OnEnable() => Subscribe();
        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (_listening || !isActiveAndEnabled || _elementModule == null || elementChannel == null) return;
            elementChannel.AddListener<ElementSelectionRequested>(HandleSelection);
            elementChannel.AddListener<ElementStateRequested>(PublishState);
            _elementModule.ElementChanged += HandleChanged;
            _listening = true;
            PublishState(null);
        }

        private void Unsubscribe()
        {
            if (!_listening) return;
            elementChannel.RemoveListener<ElementSelectionRequested>(HandleSelection);
            elementChannel.RemoveListener<ElementStateRequested>(PublishState);
            if (_elementModule != null) _elementModule.ElementChanged -= HandleChanged;
            _listening = false;
        }

        private void HandleSelection(ElementSelectionRequested request) => _elementModule.SelectElement(request.Element);
        private void HandleChanged(ElementDataSO element) => elementChannel.RaiseEvent(new ElementStateChanged(element));
        private void PublishState(ElementStateRequested request) => HandleChanged(_elementModule.selectedElement);
    }
}
