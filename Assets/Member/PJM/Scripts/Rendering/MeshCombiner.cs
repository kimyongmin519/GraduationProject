using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Rendering
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts", null, null)]
    public class MeshCombiner : MonoBehaviour
    {
        [SerializeField] private BaseMeshRenderer baseMeshRenderer;
        
        void Start()
        {
            if (baseMeshRenderer == BaseMeshRenderer.MeshRenderer)
            {
                CombineMeshRenderer();
            }
            else
            {
                CombineSkinnedMeshRenderer();
            }
        }

        private void CombineMeshRenderer()
        {
            var rootFilter = GetComponent<MeshFilter>();
            var rootRenderer = GetComponent<MeshRenderer>();

            if (rootFilter == null) rootFilter = gameObject.AddComponent<MeshFilter>();
            if (rootRenderer == null) rootRenderer = gameObject.AddComponent<MeshRenderer>();

            MeshFilter[] allMeshFilters = GetComponentsInChildren<MeshFilter>();
            List<CombineInstance> combineList = new List<CombineInstance>();

            foreach (MeshFilter mf in allMeshFilters)
            {
                if (mf == rootFilter) continue;
                if (mf.sharedMesh == null) continue;

                if (mf.TryGetComponent<MeshRenderer>(out var childRenderer))
                {
                    if (rootRenderer.sharedMaterial == null)
                    {
                        rootRenderer.sharedMaterial = childRenderer.sharedMaterial;
                    }
                    childRenderer.enabled = false;
                }

                CombineInstance combineInstance = new CombineInstance
                {
                    mesh = mf.sharedMesh,
                    transform = transform.worldToLocalMatrix * mf.transform.localToWorldMatrix
                };
                combineList.Add(combineInstance);
            }

            if (combineList.Count > 0)
            {
                Mesh finalMesh = new Mesh 
                { 
                    name = "Combined Mesh",
                    indexFormat = UnityEngine.Rendering.IndexFormat.UInt32
                };
                finalMesh.CombineMeshes(combineList.ToArray(), true, true);
                rootFilter.mesh = finalMesh;
            }
            else
            {
                Debug.LogWarning("결합 가능한 MeshRenderer 없음");
            }
        }

        private void CombineSkinnedMeshRenderer()
        {
            var rootSmr = GetComponent<SkinnedMeshRenderer>();
            if (rootSmr == null) rootSmr = gameObject.AddComponent<SkinnedMeshRenderer>();

            if (TryGetComponent<MeshFilter>(out var mf)) Destroy(mf);
            if (TryGetComponent<MeshRenderer>(out var mr)) Destroy(mr);

            SkinnedMeshRenderer[] allSmrs = GetComponentsInChildren<SkinnedMeshRenderer>();
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var tangents = new List<Vector4>();
            var uvs = new List<Vector2>();
            var colors = new List<Color>();
            var boneWeights = new List<BoneWeight>();
            var trianglesBySubMesh = new List<List<int>>();
            var materials = new List<Material>();
            var sourceMaterials = new List<Material>();
            var sourceTriangles = new List<int>();
            var boneIndices = new Dictionary<(Transform bone, Matrix4x4 bindPose), int>();
            var bones = new List<Transform>();
            var bindPoses = new List<Matrix4x4>();
            Transform rootBone = null;
            Bounds? sourceBounds = null;
            bool hasNormals = true;
            bool hasTangents = true;

            foreach (SkinnedMeshRenderer smr in allSmrs)
            {
                if (smr == rootSmr) continue;
                if (smr.sharedMesh == null) continue;
                if (smr.TryGetComponent<Cloth>(out _)) continue;

                Mesh sourceMesh = smr.sharedMesh;
                int sourceVertexCount = sourceMesh.vertexCount;
                BoneWeight[] sourceBoneWeights = sourceMesh.boneWeights;
                Matrix4x4[] sourceBindPoses = sourceMesh.bindposes;
                if (sourceBoneWeights.Length != sourceVertexCount || smr.bones == null || smr.bones.Length == 0 ||
                    sourceBindPoses.Length != smr.bones.Length)
                {
                    Debug.LogWarning($"{smr.name}: 유효한 bone weight 또는 bones가 없어 SkinnedMesh 결합에서 제외했습니다.", smr);
                    continue;
                }

                int[] remappedBoneIndices = new int[smr.bones.Length];
                bool hasInvalidBone = false;
                for (int i = 0; i < smr.bones.Length; i++)
                {
                    Transform bone = smr.bones[i];
                    if (bone == null)
                    {
                        hasInvalidBone = true;
                        break;
                    }
                    
                    Matrix4x4 bindPose = sourceBindPoses[i]
                                         * smr.transform.worldToLocalMatrix
                                         * rootSmr.transform.localToWorldMatrix;

                    var key = (bone, bindPose);

                    if (!boneIndices.TryGetValue(key, out int boneIndex))
                    {
                        boneIndex = bones.Count;
                        boneIndices.Add(key, boneIndex);
                        bones.Add(bone);
                        bindPoses.Add(bindPose);
                    }

                    remappedBoneIndices[i] = boneIndex;
                }

                if (hasInvalidBone)
                { 
                    Debug.LogWarning($"{smr.name}: 비어 있는 bone 참조가 있어 SkinnedMesh 결합에서 제외했습니다.", smr);
                    continue;
                }

                Vector3[] sourceVertices = sourceMesh.vertices;
                Vector3[] sourceNormals = sourceMesh.normals;
                Vector4[] sourceTangents = sourceMesh.tangents;
                Vector2[] sourceUvs = sourceMesh.uv;
                Color[] sourceColors = sourceMesh.colors;
                Matrix4x4 sourceToRoot = rootSmr.transform.worldToLocalMatrix * smr.transform.localToWorldMatrix;
                Matrix4x4 normalMatrix = sourceToRoot.inverse.transpose;
                int vertexOffset = vertices.Count;

                hasNormals &= sourceNormals.Length == sourceVertexCount;
                hasTangents &= sourceTangents.Length == sourceVertexCount;
                for (int i = 0; i < sourceVertexCount; i++)
                {
                    vertices.Add(sourceToRoot.MultiplyPoint3x4(sourceVertices[i]));
                    normals.Add(sourceNormals.Length == sourceVertexCount
                        ? normalMatrix.MultiplyVector(sourceNormals[i]).normalized
                        : Vector3.up);
                    tangents.Add(sourceTangents.Length == sourceVertexCount
                        ? new Vector4(sourceToRoot.MultiplyVector(sourceTangents[i]).normalized.x,
                            sourceToRoot.MultiplyVector(sourceTangents[i]).normalized.y,
                            sourceToRoot.MultiplyVector(sourceTangents[i]).normalized.z,
                            sourceTangents[i].w)
                        : new Vector4(1f, 0f, 0f, 1f));
                    uvs.Add(sourceUvs.Length == sourceVertexCount ? sourceUvs[i] : Vector2.zero);
                    colors.Add(sourceColors.Length == sourceVertexCount ? sourceColors[i] : Color.white);
                    boneWeights.Add(RemapBoneWeight(sourceBoneWeights[i], remappedBoneIndices));
                }

                smr.GetSharedMaterials(sourceMaterials);
                for (int subMeshIndex = 0; subMeshIndex < sourceMesh.subMeshCount; subMeshIndex++)
                {
                    Material material = subMeshIndex < sourceMaterials.Count
                        ? sourceMaterials[subMeshIndex]
                        : smr.sharedMaterial;

                    // 같은 머티리얼을 공유하는 부품은 처음 등장한 슬롯에 모은다.
                    int slot = materials.IndexOf(material);
                    if (slot < 0)
                    {
                        slot = materials.Count;
                        materials.Add(material);
                        trianglesBySubMesh.Add(new List<int>());
                    }

                    sourceMesh.GetTriangles(sourceTriangles, subMeshIndex);
                    List<int> triangles = trianglesBySubMesh[slot];
                    foreach (int triangle in sourceTriangles)
                        triangles.Add(vertexOffset + triangle);
                }

                rootBone ??= smr.rootBone;
                // 원본 렌더러의 애니메이션 여유 범위를 결합 메시 좌표로 모은다.
                Transform sourceBoundsRoot = smr.rootBone != null ? smr.rootBone : smr.transform;
                Matrix4x4 boundsToRoot = rootSmr.transform.worldToLocalMatrix * sourceBoundsRoot.localToWorldMatrix;
                Bounds partBounds = TransformBounds(smr.localBounds, boundsToRoot);
                if (sourceBounds is Bounds combinedBounds)
                {
                    combinedBounds.Encapsulate(partBounds);
                    sourceBounds = combinedBounds;
                }
                else
                {
                    sourceBounds = partBounds;
                }

                smr.enabled = false;
            }

            if (vertices.Count > 0)
            {
                Mesh finalMesh = new Mesh
                {
                    name = "Combined Skinned Mesh",
                    indexFormat = UnityEngine.Rendering.IndexFormat.UInt32
                };

                finalMesh.SetVertices(vertices);
                finalMesh.SetUVs(0, uvs);
                finalMesh.SetColors(colors);
                finalMesh.boneWeights = boneWeights.ToArray();
                finalMesh.bindposes = bindPoses.ToArray();
                finalMesh.subMeshCount = trianglesBySubMesh.Count;
                for (int i = 0; i < trianglesBySubMesh.Count; i++)
                    finalMesh.SetTriangles(trianglesBySubMesh[i], i, false);

                if (hasNormals)
                    finalMesh.SetNormals(normals);
                else
                    finalMesh.RecalculateNormals();

                if (hasTangents)
                    finalMesh.SetTangents(tangents);
                finalMesh.RecalculateBounds();

                rootSmr.sharedMesh = finalMesh;
                rootSmr.bones = bones.ToArray();
                rootSmr.rootBone = rootBone != null ? rootBone : rootSmr.transform;
                rootSmr.sharedMaterials = materials.ToArray();
                // 결합 메시의 Visual 좌표를 Bounds가 사용하는 Root Bone 좌표로 변환합니다.
                Matrix4x4 boundsMatrix = rootSmr.rootBone.worldToLocalMatrix * rootSmr.transform.localToWorldMatrix;
                Bounds rendererBounds = finalMesh.bounds;
                if (sourceBounds is Bounds animationBounds)
                    rendererBounds.Encapsulate(animationBounds);
                rootSmr.localBounds = TransformBounds(rendererBounds, boundsMatrix);
            }
            else
            {
                Debug.LogWarning("결합 가능한 SkinnedMeshRenderer 없음");
            }
        }

        private static Bounds TransformBounds(Bounds source, Matrix4x4 matrix)
        {
            Vector3 min = source.min;
            Vector3 max = source.max;
            Bounds result = new Bounds(matrix.MultiplyPoint3x4(source.center), Vector3.zero);

            // 회전과 크기 변화를 반영하도록 박스의 여덟 모서리를 모두 변환합니다.
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3(
                    (i & 1) == 0 ? min.x : max.x,
                    (i & 2) == 0 ? min.y : max.y,
                    (i & 4) == 0 ? min.z : max.z);
                result.Encapsulate(matrix.MultiplyPoint3x4(corner));
            }

            return result;
        }

        private static BoneWeight RemapBoneWeight(BoneWeight source, IReadOnlyList<int> remappedBoneIndices)
        {
            source.boneIndex0 = remappedBoneIndices[source.boneIndex0];
            source.boneIndex1 = remappedBoneIndices[source.boneIndex1];
            source.boneIndex2 = remappedBoneIndices[source.boneIndex2];
            source.boneIndex3 = remappedBoneIndices[source.boneIndex3];
            return source;
        }
    }
}
