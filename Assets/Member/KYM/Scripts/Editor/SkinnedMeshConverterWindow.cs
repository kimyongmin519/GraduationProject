using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    public class SkinnedMeshConverterWindow : EditorWindow
    {
        private const string Title = "스킨 메시 변환기";
        private GameObject _root;
        private Material _material;
        private Vector2 _scroll;
        private MeshRenderer[] _parts = Array.Empty<MeshRenderer>();
        private readonly HashSet<MeshRenderer> _selected = new();

        [MenuItem("Tools/KYM/스킨 메시 변환기")]
        private static void Open()
        {
            var window = GetWindow<SkinnedMeshConverterWindow>(Title);
            window.minSize = new Vector2(390, 340);
            window.Scan(Selection.activeGameObject);
        }

        private void Scan(GameObject root)
        {
            _root = root;
            _selected.Clear();
            _parts = root && !EditorUtility.IsPersistent(root)
                ? root.GetComponentsInChildren<MeshRenderer>(true)
                : Array.Empty<MeshRenderer>();
            foreach (var part in _parts)
            {
                if (CanConvert(part) && part.enabled && part.gameObject.activeSelf)
                    _selected.Add(part);
            }
        }

        private static bool CanConvert(MeshRenderer part)
        {
            return part && !part.GetComponent<SkinnedMeshRenderer>()
                && part.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh
                && !part.additionalVertexStreams && filter.sharedMesh.subMeshCount > 0;
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox("씬 또는 프리팹 모드에서 모델을 선택하세요. 각 부품의 Transform을 본으로 사용하며 병합은 MeshCombiner에 맡깁니다.", MessageType.Info);
            using (new EditorGUILayout.HorizontalScope())
            {
                var root = (GameObject)EditorGUILayout.ObjectField("대상", _root, typeof(GameObject), true);
                if (GUILayout.Button("새로고침", GUILayout.Width(80)) || root != _root)
                    Scan(root);
            }
            if (!_root || EditorUtility.IsPersistent(_root))
                return;

            _material = (Material)EditorGUILayout.ObjectField("공통 머티리얼 (선택)", _material, typeof(Material), false);
            EditorGUILayout.LabelField("비워 두면 부품별 기존 머티리얼을 유지합니다.", EditorStyles.miniLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("전체 선택"))
                    _selected.UnionWith(_parts.Where(CanConvert));
                if (GUILayout.Button("전체 해제"))
                    _selected.Clear();
            }

            using (var scroll = new EditorGUILayout.ScrollViewScope(_scroll))
            {
                _scroll = scroll.scrollPosition;
                foreach (var part in _parts)
                {
                    if (!part) continue;
                    bool valid = CanConvert(part);
                    using (new EditorGUI.DisabledScope(!valid))
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (EditorGUILayout.Toggle(valid && _selected.Contains(part), GUILayout.Width(18)))
                            _selected.Add(part);
                        else
                            _selected.Remove(part);
                        EditorGUILayout.ObjectField(part, typeof(MeshRenderer), true);
                        if (!valid) GUILayout.Label("변환 불가", GUILayout.Width(65));
                    }
                }
            }

            EditorGUILayout.HelpBox("MeshRenderer와 MeshFilter를 교체합니다. 두 컴포넌트를 직접 참조하는 필드는 다시 연결해야 합니다. 실행 취소 시 생성한 메시 파일은 유지됩니다.", MessageType.Warning);
            var targets = _parts.Where(p => p && _selected.Contains(p) && p.transform.IsChildOf(_root.transform)).ToArray();
            using (new EditorGUI.DisabledScope(targets.Length == 0 || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button($"선택한 {targets.Length}개 변환 및 메시 저장", GUILayout.Height(32)))
                {
                    string path = EditorUtility.SaveFilePanelInProject(Title, _root.name + "_SkinnedParts", "asset", "새 메시 파일을 저장할 위치를 선택하세요.");
                    if (string.IsNullOrEmpty(path)) return;
                    ConvertParts(targets, _material, AssetDatabase.GenerateUniqueAssetPath(path));
                    Scan(_root);
                    GUIUtility.ExitGUI();
                }
            }
        }

        internal static void ConvertParts(MeshRenderer[] parts, Material material, string path)
        {
            if (parts.Length == 0 || parts.Any(p => !CanConvert(p) || EditorUtility.IsPersistent(p)))
                throw new InvalidOperationException("변환 대상을 새로고침하세요.");
            if (System.IO.File.Exists(path))
                throw new InvalidOperationException("새 메시 파일 경로를 선택하세요.");

            var meshes = new Dictionary<Mesh, Mesh>();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(Title);
            try
            {
                foreach (var part in parts)
                {
                    var filter = part.GetComponent<MeshFilter>();
                    var source = filter.sharedMesh;
                    if (!meshes.TryGetValue(source, out var mesh))
                    {
                        mesh = CreateMesh(source);
                        if (meshes.Count == 0)
                            AssetDatabase.CreateAsset(mesh, path);
                        else
                            AssetDatabase.AddObjectToAsset(mesh, path);
                        meshes.Add(source, mesh);
                    }

                    var obj = part.gameObject;
                    var materials = material ? Enumerable.Repeat(material, mesh.subMeshCount).ToArray() : part.sharedMaterials;
                    var shadows = part.shadowCastingMode;
                    var receive = part.receiveShadows;
                    var layer = part.renderingLayerMask;
                    var probes = part.lightProbeUsage;
                    var reflections = part.reflectionProbeUsage;
                    var anchor = part.probeAnchor;
                    bool wasEnabled = part.enabled;
                    Undo.DestroyObjectImmediate(part);
                    Undo.DestroyObjectImmediate(filter);
                    if (part || filter)
                        throw new InvalidOperationException($"{obj.name}의 기존 컴포넌트를 제거할 수 없습니다. 의존 컴포넌트를 확인하세요.");
                    var skin = Undo.AddComponent<SkinnedMeshRenderer>(obj);
                    skin.sharedMesh = mesh;
                    skin.bones = new[] { obj.transform };
                    skin.localBounds = mesh.bounds;
                    skin.sharedMaterials = materials;
                    skin.shadowCastingMode = shadows;
                    skin.receiveShadows = receive;
                    skin.renderingLayerMask = layer;
                    skin.lightProbeUsage = probes;
                    skin.reflectionProbeUsage = reflections;
                    skin.probeAnchor = anchor;
                    skin.enabled = wasEnabled;
                }
                AssetDatabase.SaveAssetIfDirty(meshes.Values.First());
                Undo.CollapseUndoOperations(group);
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);
                if (meshes.Count > 0) AssetDatabase.DeleteAsset(path);
                throw;
            }
        }

        private static Mesh CreateMesh(Mesh source)
        {
            // 읽기 전용 FBX도 런타임 병합이 가능하도록 새 메시로 복사한다.
            var mesh = new Mesh
            {
                name = source.name,
                indexFormat = source.indexFormat,
                vertices = source.vertices,
                normals = source.normals,
                tangents = source.tangents,
                colors = source.colors,
                bindposes = new[] { Matrix4x4.identity },
                boneWeights = Enumerable.Repeat(new BoneWeight { weight0 = 1f }, source.vertexCount).ToArray(),
                subMeshCount = source.subMeshCount
            };
            var uv = new List<Vector4>();
            for (int i = 0; i < 8; i++)
            {
                source.GetUVs(i, uv);
                if (uv.Count > 0) mesh.SetUVs(i, uv);
            }
            for (int i = 0; i < source.subMeshCount; i++)
                mesh.SetIndices(source.GetIndices(i), source.GetTopology(i), i, false);
            mesh.bounds = source.bounds;
            return mesh;
        }
    }
}
