using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.Editor
{
    internal sealed class AnimationSoundPreview : IDisposable
    {
        private readonly PreviewRenderUtility _preview;
        private readonly GameObject _model;
        private readonly Animator _animator;
        private PlayableDirector _director;
        private TimelineAsset _timeline;
        private Bounds _bounds;
        private RigBuilder _rigBuilder;
        private Material _groundMaterial;
        private Texture2D _groundTexture;
        private float _sampleTime;

        public AnimationSoundPreview(GameObject source, AnimationClip clip)
        {
            _preview = new PreviewRenderUtility();
            try
            {
                var staging = EditorUtility.CreateGameObjectWithHideFlags("미리보기 복제 준비", HideFlags.HideAndDontSave);
                staging.SetActive(false);
                _preview.AddSingleGO(staging);
                try
                {
                    _model = UnityEngine.Object.Instantiate(source, staging.transform, false);
                    _model.name = source.name;
                    foreach (Transform child in _model.GetComponentsInChildren<Transform>(true))
                        child.gameObject.hideFlags = HideFlags.HideAndDontSave;

                    foreach (Component component in _model.GetComponentsInChildren<Component>(true))
                    {
                        if (component == null || component is Transform || component is Renderer
                            || component is MeshFilter || component is Animator
                            || component is RigBuilder || component is Rig || component is RigTransform
                            || component is IRigConstraint) continue;
                        UnityEngine.Object.DestroyImmediate(component);
                    }

                    _animator = _model.GetComponent<Animator>();
                    if (_animator == null) _animator = _model.AddComponent<Animator>();
                    foreach (Animator animator in _model.GetComponentsInChildren<Animator>(true))
                    {
                        if (animator != _animator) UnityEngine.Object.DestroyImmediate(animator);
                    }
                    _animator.runtimeAnimatorController = null;
                    _animator.enabled = true;
                    _model.transform.SetParent(null, false);
                    _model.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    _preview.AddSingleGO(_model);
                    _model.SetActive(true);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(staging);
                }

                foreach (SkinnedMeshRenderer skin in _model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    skin.updateWhenOffscreen = true;
                _animator.applyRootMotion = true;
                _animator.fireEvents = false;
                _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                _animator.Rebind();
                _timeline = ScriptableObject.CreateInstance<TimelineAsset>();
                _timeline.hideFlags = HideFlags.HideAndDontSave;
                var track = _timeline.CreateTrack<AnimationTrack>(null, "미리보기 애니메이션");
                track.trackOffset = TrackOffset.ApplyTransformOffsets;
                TimelineClip timelineClip = track.CreateClip(clip);
                timelineClip.start = 0d;
                timelineClip.duration = clip.length + 0.0001d;
                ((AnimationPlayableAsset)timelineClip.asset).applyFootIK = false;
                _director = _model.AddComponent<PlayableDirector>();
                _director.playOnAwake = false;
                _director.timeUpdateMode = DirectorUpdateMode.Manual;
                _director.extrapolationMode = DirectorWrapMode.Hold;
                _director.playableAsset = _timeline;
                _director.SetGenericBinding(track, _animator);
                _rigBuilder = _model.GetComponent<RigBuilder>();
                _director.RebuildGraph();
                Sample(0f);
                Frame();
                CreateGround();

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
            _sampleTime = time;
            _director.time = time;
            if (_rigBuilder != null) _rigBuilder.UpdatePreviewGraph(_director.playableGraph);
            _director.Evaluate();
        }

        private void CreateGround()
        {
            const int resolution = 64;
            _groundTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Point
            };
            var pixels = new Color[resolution * resolution];
            for (int y = 0; y < resolution; y++)
                for (int x = 0; x < resolution; x++)
                    pixels[y * resolution + x] = x == 0 || y == 0
                        ? new Color(0.28f, 0.31f, 0.34f) : new Color(0.16f, 0.18f, 0.2f);
            _groundTexture.SetPixels(pixels);
            _groundTexture.Apply();

            float size = Mathf.Max(6f, _bounds.size.magnitude * 2f);
            _groundMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            _groundMaterial.SetTexture("_BaseMap", _groundTexture);
            _groundMaterial.SetTextureScale("_BaseMap", Vector2.one * size);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "미리보기 기준 바닥";
            ground.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DestroyImmediate(ground.GetComponent<Collider>());
            ground.transform.position = new Vector3(_bounds.center.x, 0f, _bounds.center.z);
            ground.transform.localScale = Vector3.one * (size / 10f);
            ground.GetComponent<Renderer>().sharedMaterial = _groundMaterial;
            _preview.AddSingleGO(ground);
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
            Sample(_sampleTime);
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
            if (_director != null) _director.Stop();
            if (_rigBuilder != null) _rigBuilder.StopPreview();
            _preview.Cleanup();
            if (_timeline != null)
            {
                foreach (TrackAsset track in new System.Collections.Generic.List<TrackAsset>(_timeline.GetRootTracks()))
                    _timeline.DeleteTrack(track);
                UnityEngine.Object.DestroyImmediate(_timeline);
            }
            if (_groundMaterial != null) UnityEngine.Object.DestroyImmediate(_groundMaterial);
            if (_groundTexture != null) UnityEngine.Object.DestroyImmediate(_groundTexture);
        }
    }
}
