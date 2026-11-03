using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Member.KYM.Scripts.Editor
{
    // 원본의 메시와 머티리얼만 미리보기 씬에 복사하여 게임 스크립트 실행을 막는다.
    internal sealed class ItemIconCaptureRenderer : IDisposable
    {
        private readonly PreviewRenderUtility _preview;
        private readonly GameObject _model;
        private readonly List<MeshRenderer> _renderers = new();
        private readonly List<Mesh> _bakedMeshes = new();
        private readonly Quaternion _sourceRotation;

        public ItemIconCaptureRenderer(GameObject source)
        {
            _preview = new PreviewRenderUtility();
            _model = EditorUtility.CreateGameObjectWithHideFlags("아이콘 촬영 대상", HideFlags.HideAndDontSave);
            _preview.AddSingleGO(_model);
            _sourceRotation = source.transform.localRotation;
            _model.transform.localScale = source.transform.localScale;

            try
            {
                var transforms = new Dictionary<Transform, Transform> { [source.transform] = _model.transform };
                foreach (Renderer renderer in source.GetComponentsInChildren<Renderer>(true))
                {
                    if (!renderer.enabled || !IsVisible(renderer.transform, source.transform)) continue;

                    Mesh mesh;
                    if (renderer is MeshRenderer)
                    {
                        MeshFilter filter = renderer.GetComponent<MeshFilter>();
                        mesh = filter != null ? filter.sharedMesh : null;
                    }
                    else if (renderer is SkinnedMeshRenderer skinned)
                    {
                        if (skinned.sharedMesh == null) continue;
                        mesh = new Mesh { name = "아이콘 촬영 메시", hideFlags = HideFlags.HideAndDontSave };
                        _bakedMeshes.Add(mesh);
                        skinned.BakeMesh(mesh);
                    }
                    else continue;

                    if (mesh == null) continue;
                    Transform parent = CopyTransform(renderer.transform, source.transform, transforms);
                    GameObject visual = EditorUtility.CreateGameObjectWithHideFlags("촬영 메시", HideFlags.HideAndDontSave);
                    _preview.AddSingleGO(visual);
                    visual.transform.SetParent(parent, false);
                    visual.AddComponent<MeshFilter>().sharedMesh = mesh;
                    MeshRenderer copy = visual.AddComponent<MeshRenderer>();
                    copy.sharedMaterials = renderer.sharedMaterials;
                    copy.shadowCastingMode = ShadowCastingMode.Off;
                    copy.receiveShadows = false;
                    copy.lightProbeUsage = LightProbeUsage.Off;
                    copy.reflectionProbeUsage = ReflectionProbeUsage.Off;
                    _renderers.Add(copy);
                }

                if (_renderers.Count == 0)
                    throw new InvalidOperationException("촬영할 활성 메시가 없습니다. 프리팹의 비주얼과 Renderer 활성 상태를 확인해 주세요.");

                Camera camera = _preview.camera;
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.clear;
                camera.allowHDR = false;
                camera.allowMSAA = false;
                _preview.lights[0].transform.rotation = Quaternion.Euler(35f, -35f, 0f);
                _preview.lights[1].transform.rotation = Quaternion.Euler(340f, 140f, 0f);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private static bool IsVisible(Transform target, Transform root)
        {
            // 프리팹 에셋은 씬 활성 상태 대신 자식의 activeSelf를 기준으로 검사한다.
            for (Transform current = target; current != root; current = current.parent)
                if (!current.gameObject.activeSelf) return false;
            return true;
        }

        private Transform CopyTransform(Transform source, Transform root, Dictionary<Transform, Transform> copies)
        {
            if (copies.TryGetValue(source, out Transform existing)) return existing;
            Transform parent = CopyTransform(source.parent, root, copies);
            GameObject copy = EditorUtility.CreateGameObjectWithHideFlags(source.name, HideFlags.HideAndDontSave);
            _preview.AddSingleGO(copy);
            copy.transform.SetParent(parent, false);
            copy.transform.SetLocalPositionAndRotation(source.localPosition, source.localRotation);
            copy.transform.localScale = source.localScale;
            copies.Add(source, copy.transform);
            return copy.transform;
        }

        public Texture2D Capture(ItemIconCaptureSettings settings)
        {
            _model.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(settings.rotation) * _sourceRotation);
            Bounds bounds = _renderers[0].bounds;
            foreach (MeshRenderer renderer in _renderers) bounds.Encapsulate(renderer.bounds);
            _model.transform.position = -bounds.center;

            float halfSize = Mathf.Max(bounds.extents.x, bounds.extents.y, 0.001f);
            Camera camera = _preview.camera;
            camera.orthographicSize = halfSize * settings.padding / settings.zoom;
            float distance = bounds.size.magnitude * 2f + 1f;
            camera.transform.SetPositionAndRotation(new Vector3(
                settings.offset.x * camera.orthographicSize * 2f,
                settings.offset.y * camera.orthographicSize * 2f, -distance), Quaternion.identity);
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = distance + bounds.extents.z + 10f;
            _preview.lights[0].intensity = settings.keyLight;
            _preview.lights[1].intensity = settings.fillLight;
            _preview.ambientColor = Color.white * settings.ambientLight;

            _preview.BeginPreview(new Rect(0f, 0f, settings.resolution, settings.resolution), GUIStyle.none);
            Texture result;
            try
            {
                _preview.Render(allowScriptableRenderPipeline: true, updatefov: false);
            }
            finally
            {
                result = _preview.EndPreview();
            }

            return ReadTransparentTexture(result, settings.resolution);
        }

        private static Texture2D ReadTransparentTexture(Texture source, int resolution)
        {
            RenderTexture previousTarget = RenderTexture.active;
            bool previousSrgb = GL.sRGBWrite;
            RenderTexture target = RenderTexture.GetTemporary(resolution, resolution, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Texture2D texture = null;
            try
            {
                GL.sRGBWrite = QualitySettings.activeColorSpace == ColorSpace.Linear;
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                // EndStaticPreview는 RGB로 읽으므로 투명 배경을 보존하기 위해 RGBA로 직접 읽는다.
                texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, false)
                {
                    name = "아이템 아이콘 미리보기",
                    hideFlags = HideFlags.HideAndDontSave
                };
                texture.ReadPixels(new Rect(0f, 0f, resolution, resolution), 0, 0);
                texture.Apply(false, false);
                return texture;
            }
            catch
            {
                if (texture != null) Object.DestroyImmediate(texture);
                throw;
            }
            finally
            {
                GL.sRGBWrite = previousSrgb;
                RenderTexture.active = previousTarget;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        public void Dispose()
        {
            _preview.Cleanup();
            foreach (Mesh mesh in _bakedMeshes) Object.DestroyImmediate(mesh);
            _bakedMeshes.Clear();
        }
    }
}
