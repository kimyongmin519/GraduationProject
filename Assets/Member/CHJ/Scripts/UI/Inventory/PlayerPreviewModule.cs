using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.ItemSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;
using UnityEngine.Rendering;
using ArmorDataSO = Member.KDH._03.Scripts.Item.DataSO.ArmorDataSO;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 플레이어의 자식으로 둔다. 전용 카메라로 플레이어만 찍는다.
    public class PlayerPreviewModule : MonoBehaviour, IModule, IPlayerPreview
    {
        [SerializeField, Tooltip("InventoryUI와 같은 채널")] private GameEventChannelSO playerChannel;
        [SerializeField] private Camera previewCamera;
        [SerializeField, Tooltip("그림자만 찍는다. 보는 쪽으로 그림자가 진다")] private Camera shadowCamera;
        [SerializeField, Tooltip("입혀 본 모습을 찍는다")] private Camera tryOnCamera;
        [SerializeField, Tooltip("찍을 때만 켜지는 빛")] private Light[] lights;
        [SerializeField, Tooltip("무기가 붙는 오브젝트의 이름")] private string weaponRootName = "Weapons";

        private readonly List<(Renderer renderer, int layer, uint lightLayer)> _targets = new();
        private readonly List<(Mesh mesh, Material[] materials, Transform parent, Matrix4x4 local)> _triedParts = new();
        private AbstractItemDataSO _tried; // 입혀 보는 동안만 있음
        private Transform _body;
        private PlayerWeaponHolder _weaponHolder;
        private PlayerArmorHolder _armorHolder;

        public void Initialize(ModuleOwner owner)
        {
            _body = owner.GetModule<PlayerRenderer>().transform;
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
            _weaponHolder.OnWeaponChanged += HandleWeaponChanged;
            _armorHolder = owner.GetModule<PlayerArmorHolder>();
            _armorHolder.Changed += FindTargets;
            playerChannel.AddListener<PreviewRequestEvent>(HandleRequest);
            RenderPipelineManager.beginCameraRendering += HandleBeginRender;
            RenderPipelineManager.endCameraRendering += HandleEndRender;
        }

        private void OnDestroy()
        {
            if (_weaponHolder != null) _weaponHolder.OnWeaponChanged -= HandleWeaponChanged;
            if (_armorHolder != null) _armorHolder.Changed -= FindTargets;
            playerChannel.RemoveListener<PreviewRequestEvent>(HandleRequest);
            RenderPipelineManager.beginCameraRendering -= HandleBeginRender;
            RenderPipelineManager.endCameraRendering -= HandleEndRender;
        }

        public void Show()
        {
            FindTargets();
            SetCameras(true);
        }

        public void Hide()
        {
            SetCameras(false);
            StopTryOn();
        }

        public void TryOn(AbstractItemDataSO item)
        {
            _tried = item;
            _triedParts.Clear();
            if (item is WeaponDataSO weapon) AddParts(weapon.WeaponPrefab.transform, weaponRootName);
            else if (item is ArmorDataSO armor && armor.armorPrefab != null)
            {
                foreach (string bone in armor.GetBoneNames()) AddParts(armor.armorPrefab.transform, bone);
            }
            FindTargets();
            tryOnCamera.enabled = true;
        }

        public void StopTryOn()
        {
            if (_tried == null) return;
            _tried = null;
            if (tryOnCamera != null) tryOnCamera.enabled = false;
            if (_body != null) FindTargets();
        }

        // 실제로 장착할 때처럼 프리팹의 크기만 따르고, 위치와 회전은 붙는 곳에 맞춘다.
        private void AddParts(Transform prefab, string parentName)
        {
            Transform parent = _body.GetComponentsInChildren<Transform>().FirstOrDefault(child => child.name == parentName);
            if (parent == null) return;
            Matrix4x4 root = Matrix4x4.Scale(prefab.localScale) * prefab.worldToLocalMatrix;
            foreach (MeshRenderer part in prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                Mesh mesh = part.GetComponent<MeshFilter>().sharedMesh;
                if (mesh != null) _triedParts.Add((mesh, part.sharedMaterials, parent, root * part.transform.localToWorldMatrix));
            }
        }

        private void SetCameras(bool isOn)
        {
            if (previewCamera != null) previewCamera.enabled = isOn;
            if (shadowCamera != null) shadowCamera.enabled = isOn;
        }

        private void FindTargets()
        {
            _targets.Clear();
            foreach (Renderer target in _body.GetComponentsInChildren<Renderer>())
            {
                if (!IsReplaced(target.transform)) _targets.Add((target, target.gameObject.layer, target.renderingLayerMask));
            }
        }

        // 입혀 보는 동안에는 같은 부위에 장착한 것을 찍지 않는다.
        private bool IsReplaced(Transform target) => _tried switch
        {
            WeaponDataSO => _weaponHolder.CurrentEquipWeapon != null && target.IsChildOf(_weaponHolder.CurrentEquipWeapon.transform),
            ArmorDataSO armor => _armorHolder.GetModels(armor.armorType).Any(model => target.IsChildOf(model.transform)),
            _ => false
        };

        private void HandleBeginRender(ScriptableRenderContext context, Camera current)
        {
            if (current == shadowCamera) LayDown();
            if (current == tryOnCamera) DrawTriedParts();
            if (IsMine(current)) SetPreview(true);
        }

        private void HandleEndRender(ScriptableRenderContext context, Camera current)
        {
            if (IsMine(current)) SetPreview(false);
        }

        private bool IsMine(Camera current) =>
            current == previewCamera || current == shadowCamera || current == tryOnCamera;

        // 오브젝트를 만들지 않고 이 카메라에만 그린다.
        private void DrawTriedParts()
        {
            var settings = new RenderParams
            {
                camera = tryOnCamera,
                layer = gameObject.layer,
                renderingLayerMask = (uint)lights[0].renderingLayerMask
            };
            foreach ((Mesh mesh, Material[] materials, Transform parent, Matrix4x4 local) in _triedParts)
            {
                for (int i = 0; i < Mathf.Min(mesh.subMeshCount, materials.Length); i++)
                {
                    settings.material = materials[i];
                    Graphics.RenderMesh(settings, mesh, i, parent.localToWorldMatrix * local);
                }
            }
        }

        // 플레이어를 빛의 방향으로 바닥에 눕혀서 찍으면 그림자 모양이 된다.
        private void LayDown()
        {
            Vector3 light = shadowCamera.transform.forward;
            Matrix4x4 flat = Matrix4x4.identity;
            flat.m01 = -light.x / light.y;
            flat.m11 = 0.001f; // 0으로 하면 역행렬이 없어진다.
            flat.m21 = -light.z / light.y;

            Matrix4x4 ground = Matrix4x4.Translate(transform.position);
            shadowCamera.worldToCameraMatrix = previewCamera.worldToCameraMatrix * ground * flat * ground.inverse;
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
