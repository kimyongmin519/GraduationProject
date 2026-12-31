using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;
using UnityEngine.Rendering;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 플레이어의 자식으로 둔다. 전용 카메라로 플레이어만 찍는다.
    public class PlayerPreviewModule : MonoBehaviour, IModule, IPlayerPreview
    {
        [SerializeField, Tooltip("InventoryUI와 같은 채널")] private GameEventChannelSO playerChannel;
        [SerializeField] private Camera previewCamera;
        [SerializeField, Tooltip("찍을 때만 켜지는 빛")] private Light[] lights;

        private readonly List<(Renderer renderer, int layer, uint lightLayer)> _targets = new();
        private Transform _body;
        private PlayerWeaponHolder _weaponHolder;

        public void Initialize(ModuleOwner owner)
        {
            _body = owner.GetModule<PlayerRenderer>().transform;
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
            _weaponHolder.OnWeaponChanged += HandleWeaponChanged;
            playerChannel.AddListener<PreviewRequestEvent>(HandleRequest);
            RenderPipelineManager.beginCameraRendering += HandleBeginRender;
            RenderPipelineManager.endCameraRendering += HandleEndRender;
        }

        private void OnDestroy()
        {
            if (_weaponHolder != null) _weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
            playerChannel.RemoveListener<PreviewRequestEvent>(HandleRequest);
            RenderPipelineManager.beginCameraRendering -= HandleBeginRender;
            RenderPipelineManager.endCameraRendering -= HandleEndRender;
        }

        public void Show()
        {
            FindTargets();
            previewCamera.enabled = true;
        }

        public void Hide()
        {
            if (previewCamera != null) previewCamera.enabled = false;
        }

        private void FindTargets()
        {
            _targets.Clear();
            foreach (Renderer target in _body.GetComponentsInChildren<Renderer>())
                _targets.Add((target, target.gameObject.layer, target.renderingLayerMask));
        }

        private void HandleBeginRender(ScriptableRenderContext context, Camera current)
        {
            if (current == previewCamera) SetPreview(true);
        }

        private void HandleEndRender(ScriptableRenderContext context, Camera current)
        {
            if (current == previewCamera) SetPreview(false);
        }

        // 레이어를 바꿔서 플레이어만, 전용 빛으로만 찍히게 한다.
        private void SetPreview(bool isOn)
        {
            foreach (Light lamp in lights) lamp.enabled = isOn;
            foreach ((Renderer target, int layer, uint lightLayer) in _targets)
            {
                if (target == null) continue;
                target.gameObject.layer = isOn ? gameObject.layer : layer;
                target.renderingLayerMask = isOn ? (uint)lights[0].renderingLayerMask : lightLayer;
            }
        }

        private void HandleRequest(PreviewRequestEvent evt) => evt.Provide(this);
        private void HandleWeaponChanged(WeaponType type) => FindTargets();
    }
}
