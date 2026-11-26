using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;

namespace Member.KYM.Scripts.Editor
{
    internal sealed class AnimationSoundPreview : IDisposable
    {
        private readonly PreviewRenderUtility _preview;
        private readonly GameObject _model;
        private readonly Animator _animator;
        private PlayableGraph _graph;
        private AnimationClipPlayable _clipPlayable;
        private Bounds _bounds;

        public AnimationSoundPreview(GameObject source, AnimationClip clip)
        {
            _preview = new PreviewRenderUtility();
            _model = EditorUtility.CreateGameObjectWithHideFlags(source.name, HideFlags.HideAndDontSave);
            _preview.AddSingleGO(_model);
            try
            {
                var transforms = new Dictionary<Transform, Transform> { [source.transform] = _model.transform };
                _model.transform.localScale = source.transform.localScale;
                foreach (Transform child in source.GetComponentsInChildren<Transform>(true))
                {
                    if (child == source.transform) continue;
                    var copy = EditorUtility.CreateGameObjectWithHideFlags(child.name, HideFlags.HideAndDontSave);
                    _preview.AddSingleGO(copy);
                    copy.transform.SetParent(transforms[child.parent], false);
                    copy.transform.SetLocalPositionAndRotation(child.localPosition, child.localRotation);
                    copy.transform.localScale = child.localScale;
                    copy.SetActive(child.gameObject.activeSelf);
                    transforms.Add(child, copy.transform);
                }

                foreach (Renderer renderer in source.GetComponentsInChildren<Renderer>(true))
                {
                    GameObject target = transforms[renderer.transform].gameObject;
                    Renderer copy;
                    if (renderer is SkinnedMeshRenderer skin)
                    {
                        var skinned = target.AddComponent<SkinnedMeshRenderer>();
                        skinned.sharedMesh = skin.sharedMesh;
                        skinned.bones = Array.ConvertAll(skin.bones,
                            bone => bone != null && transforms.TryGetValue(bone, out Transform mapped) ? mapped : null);
                        skinned.rootBone = skin.rootBone != null && transforms.TryGetValue(skin.rootBone, out Transform root)
                            ? root : _model.transform;
                        skinned.localBounds = skin.localBounds;
                        skinned.updateWhenOffscreen = true;
                        if (skin.sharedMesh != null)
                            for (int i = 0; i < skin.sharedMesh.blendShapeCount; i++)
                                skinned.SetBlendShapeWeight(i, skin.GetBlendShapeWeight(i));
                        copy = skinned;
                    }
                    else if (renderer is MeshRenderer)
                    {
                        MeshFilter filter = renderer.GetComponent<MeshFilter>();
                        if (filter == null) continue;
                        target.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                        copy = target.AddComponent<MeshRenderer>();
                    }
                    else continue;

                    copy.sharedMaterials = renderer.sharedMaterials;
                    copy.enabled = renderer.enabled;
                }

                _animator = _model.AddComponent<Animator>();
                Animator sourceAnimator = source.GetComponent<Animator>();
                if (sourceAnimator != null) _animator.avatar = sourceAnimator.avatar;
                _animator.applyRootMotion = false;
                _animator.fireEvents = false;
                _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                _graph = PlayableGraph.Create("사운드 편집 애니메이션 미리보기");
                _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                _clipPlayable = AnimationClipPlayable.Create(_graph, clip);
                _clipPlayable.SetApplyFootIK(false);
                _clipPlayable.SetApplyPlayableIK(false);
                _clipPlayable.SetSpeed(0d);
                var output = AnimationPlayableOutput.Create(_graph, "모델", _animator);
                output.SetSourcePlayable(_clipPlayable);
                _graph.Play();
                Sample(0f);
                Frame();

                _preview.camera.fieldOfView = 30f;
                _preview.camera.clearFlags = CameraClearFlags.SolidColor;
                _preview.camera.backgroundColor = new Color(0.12f, 0.13f, 0.15f);
                _preview.camera.allowHDR = false;
                UniversalAdditionalCameraData cameraData = _preview.camera.GetUniversalAdditionalCameraData();
                cameraData.renderPostProcessing = false;
                cameraData.volumeLayerMask = 0;
                cameraData.renderShadows = false;
                _preview.lights[0].intensity = 3f;
                _preview.lights[0].transform.rotation = Quaternion.Euler(40f, 35f, 0f);
                _preview.lights[1].intensity = 1.8f;
                _preview.lights[1].transform.rotation = Quaternion.Euler(330f, 160f, 0f);
                _preview.ambientColor = Color.white * 0.8f;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public void Sample(float time)
        {
            _clipPlayable.SetTime(time);
            _graph.Evaluate(0f);
        }

        public void Frame()
        {
            Renderer[] renderers = _model.GetComponentsInChildren<Renderer>();
            bool found = false;
            foreach (Renderer renderer in renderers)
            {
                if (!renderer.enabled) continue;
                if (!found) { _bounds = renderer.bounds; found = true; }
                else _bounds.Encapsulate(renderer.bounds);
            }
            if (!found) _bounds = new Bounds(Vector3.up, Vector3.one * 2f);
        }

        public Texture Draw(Rect rect, Vector2 orbit, float zoom)
        {
            float radius = Mathf.Max(0.1f, _bounds.extents.magnitude);
            float distance = radius / Mathf.Sin(15f * Mathf.Deg2Rad) * zoom;
            Quaternion rotation = Quaternion.Euler(orbit.y, orbit.x, 0f);
            Camera camera = _preview.camera;
            camera.transform.SetPositionAndRotation(_bounds.center + rotation * (Vector3.back * distance), rotation);
            camera.nearClipPlane = Mathf.Max(0.001f, distance - radius * 2f);
            camera.farClipPlane = distance + radius * 3f + 1f;
            _preview.BeginPreview(rect, GUIStyle.none);
            Texture result;
            try { _preview.Render(allowScriptableRenderPipeline: true); }
            finally { result = _preview.EndPreview(); }
            return result;
        }

        public void Dispose()
        {
            if (_graph.IsValid()) _graph.Destroy();
            _preview.Cleanup();
        }
    }
}
