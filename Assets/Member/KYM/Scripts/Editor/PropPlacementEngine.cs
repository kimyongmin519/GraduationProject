using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.Editor
{
    public sealed class PropPlacement
    {
        public GameObject Prefab;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
        public Bounds LocalBounds;
        public Vector3 SurfacePoint;
        public Vector3 Normal;
        public float Radius;
        public Vector3 Center => Position + Rotation * Vector3.Scale(LocalBounds.center, Scale);
        public Vector3 HalfSize => Vector3.Scale(LocalBounds.extents, Scale);
    }

    public sealed class PropPlacementBatch
    {
        public string Name;
        public int Requested;
        public readonly List<PropPlacement> Items = new();
    }

    // 씬을 바꾸지 않는 배치 계획과 실제 Undo 생성을 분리한다.
    public sealed class PropPlacementEngine
    {
        struct Triangle { public Vector3 a, b, c, normal; }
        sealed class Surface
        {
            public MeshFilter filter;
            public Bounds bounds;
            public Triangle[] triangles;
            public bool selected;
        }
        struct Occupant { public Vector3 center; public float radius; public float y; }
        public struct SurfaceHit
        {
            public Vector3 point, normal;
            public GameObject surface;
        }

        readonly Scene _scene;
        readonly PropPlacementOptions _options;
        readonly List<Surface> _surfaces = new();
        readonly List<Surface> _selected = new();
        readonly HashSet<GameObject> _supportObjects = new();
        readonly Dictionary<GameObject, Bounds> _prefabBounds = new();
        readonly List<Occupant> _occupied = new();
        readonly List<PropPrefabEntry> _palette;
        readonly HashSet<GameObject> _prefabSources;
        readonly Dictionary<Collider, bool> _registeredColliders = new();
        readonly System.Random _random;
        readonly float _surfaceRayTop;
        float _area;
        public int SurfaceCount => _selected.Count;
        internal bool HasPrefabs => _palette.Count > 0;
        public int ExistingCount { get; private set; }
        public string RejectionSummary => $"표면 {NoSurface} / 경사 {SlopeRejected} / 가장자리 {EdgeRejected} / 간격 {SpacingRejected} / 장애물 {ObstacleRejected}";
        public int NoSurface, SlopeRejected, EdgeRejected, SpacingRejected, ObstacleRejected;

        public PropPlacementEngine(Scene scene, PropPlacementOptions options, GameObject[] selection, int seed,
            IEnumerable<PropPlacement> pending = null)
        {
            _scene = scene;
            _options = options;
            _random = new System.Random(seed);
            _palette = options.prefabs.Where(e => e.prefab != null && e.weight > 0 &&
                PrefabUtility.IsPartOfPrefabAsset(e.prefab)).ToList();
            _prefabSources = new HashSet<GameObject>(_palette.Select(entry => entry.prefab));
            var selectedFilters = selection == null ? null : new HashSet<MeshFilter>(selection
                .Where(g => g != null && g.scene == scene).SelectMany(g => g.GetComponentsInChildren<MeshFilter>()));
            var filters = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>())
                .Where(f => f.sharedMesh != null && f.TryGetComponent<MeshRenderer>(out var r) && r.enabled &&
                    (options.surfaceMask.value & (1 << f.gameObject.layer)) != 0)
                .OrderBy(f => HierarchyKey(f.transform), StringComparer.Ordinal);
            foreach (var filter in filters)
            {
                var surface = ReadSurface(filter);
                surface.selected = selectedFilters == null || selectedFilters.Contains(filter);
                _surfaces.Add(surface);
                if (!surface.selected) continue;
                _selected.Add(surface);
                _supportObjects.Add(filter.gameObject);
                _area += surface.bounds.size.x * surface.bounds.size.z;
            }
            _surfaceRayTop = _surfaces.Count == 0 ? 1000 : _surfaces.Max(s => s.bounds.max.y) + 10;
            CollectOccupants();
            ExistingCount = _occupied.Count;
            if (pending != null) foreach (var p in pending) AddOccupied(p);
        }

        internal PropPlacementEngine(PropPlacementEngine source, int seed, IEnumerable<PropPlacement> pending)
        {
            _scene = source._scene;
            _options = source._options;
            _surfaces = source._surfaces;
            _selected = source._selected;
            _supportObjects = source._supportObjects;
            _palette = source._palette;
            _prefabSources = source._prefabSources;
            _registeredColliders = source._registeredColliders;
            _area = source._area;
            _surfaceRayTop = source._surfaceRayTop;
            _random = new System.Random(seed);
            _occupied.AddRange(source._occupied.Take(source.ExistingCount));
            ExistingCount = _occupied.Count;
            foreach (var placement in pending) AddOccupied(placement);
        }

        static string HierarchyKey(Transform t)
        {
            string key = t.GetSiblingIndex().ToString("D6");
            for (var p = t.parent; p != null; p = p.parent) key = p.GetSiblingIndex().ToString("D6") + "/" + key;
            return key;
        }

        static Surface ReadSurface(MeshFilter filter)
        {
            var mesh = filter.sharedMesh;
            var triangles = new List<Triangle>();
            var matrix = filter.transform.localToWorldMatrix;
            using (var data = MeshUtility.AcquireReadOnlyMeshData(mesh))
            {
                var vertices = new NativeArray<Vector3>(mesh.vertexCount, Allocator.Temp);
                try
                {
                    data[0].GetVertices(vertices);
                    for (int i = 0; i < vertices.Length; i++) vertices[i] = matrix.MultiplyPoint3x4(vertices[i]);
                    for (int sub = 0; sub < mesh.subMeshCount; sub++)
                    {
                        if (data[0].GetSubMesh(sub).topology != MeshTopology.Triangles) continue;
                        var indices = new NativeArray<int>(data[0].GetSubMesh(sub).indexCount, Allocator.Temp);
                        try
                        {
                            data[0].GetIndices(indices, sub);
                            for (int i = 0; i < indices.Length; i += 3)
                            {
                                Vector3 a = vertices[indices[i]], b = vertices[indices[i + 1]], c = vertices[indices[i + 2]];
                                var normal = Vector3.Cross(b - a, c - a).normalized;
                                if (normal.sqrMagnitude < .5f) continue;
                                if (normal.y < 0) normal = -normal;
                                triangles.Add(new Triangle { a = a, b = b, c = c, normal = normal });
                            }
                        }
                        finally { indices.Dispose(); }
                    }
                }
                finally { vertices.Dispose(); }
            }
            return new Surface { filter = filter, triangles = triangles.ToArray(), bounds = filter.GetComponent<MeshRenderer>().bounds };
        }

        void CollectOccupants()
        {
            var groups = new Dictionary<GameObject, Bounds>();
            foreach (var root in _scene.GetRootGameObjects())
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                if (!renderer.enabled || renderer.GetComponent<MeshFilter>() == null ||
                    _surfaces.Any(s => s.filter.gameObject == renderer.gameObject)) continue;
                // 최소 간격은 등록된 프리팹끼리 적용하고, 주변 장애물은 지정된 충돌 레이어로 검사한다.
                var prop = FindRegisteredPrefabRoot(renderer.gameObject, _prefabSources);
                if (prop == null) continue;
                if (prop.GetComponentInParent<Animator>() != null || prop.GetComponentInChildren<Animator>() != null) continue;
                if (groups.TryGetValue(prop, out var bounds)) { bounds.Encapsulate(renderer.bounds); groups[prop] = bounds; }
                else groups.Add(prop, renderer.bounds);
            }
            foreach (var item in groups.OrderBy(p => HierarchyKey(p.Key.transform), StringComparer.Ordinal))
            {
                var b = item.Value;
                _occupied.Add(new Occupant { center = b.center, radius = new Vector2(b.extents.x, b.extents.z).magnitude, y = b.min.y });
            }
        }

        internal static GameObject FindRegisteredPrefabRoot(GameObject instance, HashSet<GameObject> prefabs)
        {
            var current = instance.transform;
            while (current != null)
            {
                var root = PrefabUtility.GetNearestPrefabInstanceRoot(current.gameObject);
                if (root == null) { current = current.parent; continue; }
                for (var source = PrefabUtility.GetCorrespondingObjectFromSource(root); source != null;
                    source = PrefabUtility.GetCorrespondingObjectFromSource(source))
                    if (prefabs.Contains(source)) return root;
                current = root.transform.parent;
            }
            return null;
        }

        static bool RayTriangle(Ray ray, Triangle triangle, out float distance)
        {
            distance = 0;
            var e1 = triangle.b - triangle.a;
            var e2 = triangle.c - triangle.a;
            var p = Vector3.Cross(ray.direction, e2);
            float det = Vector3.Dot(e1, p);
            if (Mathf.Abs(det) < .000001f) return false;
            float inverse = 1f / det;
            var s = ray.origin - triangle.a;
            float u = Vector3.Dot(s, p) * inverse;
            if (u < -.00001f || u > 1.00001f) return false;
            var q = Vector3.Cross(s, e1);
            float v = Vector3.Dot(ray.direction, q) * inverse;
            if (v < -.00001f || u + v > 1.00001f) return false;
            distance = Vector3.Dot(e2, q) * inverse;
            return distance >= 0;
        }

        public bool RaySurface(Ray ray, out SurfaceHit hit)
        {
            hit = default;
            float nearest = float.PositiveInfinity;
            Surface found = null;
            Vector3 normal = default;
            foreach (var surface in _surfaces)
            {
                if (surface.filter == null || !surface.bounds.IntersectRay(ray, out var entry) || entry > nearest + .001f) continue;
                foreach (var triangle in surface.triangles)
                {
                    if (!RayTriangle(ray, triangle, out float d) || d > nearest + .001f) continue;
                    if (Mathf.Abs(d - nearest) < .001f && found != null && found.selected && !surface.selected) continue;
                    nearest = d;
                    found = surface;
                    normal = triangle.normal;
                }
            }
            if (found == null || found.filter == null) return false;
            hit = new SurfaceHit { point = ray.GetPoint(nearest), normal = normal, surface = found.filter.gameObject };
            return found.selected;
        }

        public bool SurfaceAt(float x, float z, out SurfaceHit hit)
        {
            return RaySurface(new Ray(new Vector3(x, _surfaceRayTop, z), Vector3.down), out hit);
        }

        float Next(float min, float max) => min + (float)_random.NextDouble() * (max - min);

        Bounds PrefabBounds(GameObject prefab)
        {
            if (_prefabBounds.TryGetValue(prefab, out var result)) return result;
            bool first = true;
            foreach (var renderer in prefab.GetComponentsInChildren<Renderer>())
            {
                if (renderer is ParticleSystemRenderer || !renderer.enabled) continue;
                var bounds = renderer.localBounds;
                var matrix = prefab.transform.worldToLocalMatrix * renderer.transform.localToWorldMatrix;
                foreach (var corner in Corners(bounds))
                {
                    var v = matrix.MultiplyPoint3x4(corner);
                    if (first) { result = new Bounds(v, Vector3.zero); first = false; }
                    else result.Encapsulate(v);
                }
            }
            if (first) result = new Bounds(Vector3.zero, Vector3.one * .1f);
            _prefabBounds.Add(prefab, result);
            return result;
        }

        static IEnumerable<Vector3> Corners(Bounds b)
        {
            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            for (int z = -1; z <= 1; z += 2)
                yield return b.center + Vector3.Scale(b.extents, new Vector3(x, y, z));
        }

        public bool TryPlacement(Vector2 xz, out PropPlacement placement)
        {
            placement = null;
            if (_palette.Count == 0 || !SurfaceAt(xz.x, xz.y, out var hit)) { NoSurface++; return false; }
            if (Vector3.Angle(hit.normal, Vector3.up) > _options.maxSlope) { SlopeRejected++; return false; }
            float choice = Next(0, _palette.Sum(e => e.weight));
            var prefab = _palette[_palette.Count - 1].prefab;
            foreach (var e in _palette) { choice -= e.weight; if (choice <= 0) { prefab = e.prefab; break; } }
            var bounds = PrefabBounds(prefab);
            float multiplier = Next(_options.scaleRange.x, _options.scaleRange.y);
            Vector3 scale = Vector3.Scale(prefab.transform.localScale, Vector3.one * multiplier);
            if (scale.x <= 0 || scale.y <= 0 || scale.z <= 0) { NoSurface++; return false; }
            var rotation = (_options.alignToSurface ? Quaternion.FromToRotation(Vector3.up, hit.normal) : Quaternion.identity)
                * Quaternion.Euler(0, Next(_options.yawRange.x, _options.yawRange.y), 0) * prefab.transform.localRotation;
            float bottom = Corners(bounds).Min(v => Vector3.Dot(rotation * Vector3.Scale(v, scale), hit.normal));
            var position = hit.point + hit.normal * (_options.surfaceOffset - (_options.correctPivot ? bottom : 0));
            placement = new PropPlacement
            {
                Prefab = prefab, Position = position, Rotation = rotation, Scale = scale, LocalBounds = bounds,
                SurfacePoint = hit.point, Normal = hit.normal
            };
            if (ValidatePlacement(placement)) return true;
            placement = null;
            return false;
        }

        public bool Reserve(PropPlacement placement)
        {
            if (!ValidatePlacement(placement)) return false;
            AddOccupied(placement);
            return true;
        }

        bool ValidatePlacement(PropPlacement placement)
        {
            if (!SurfaceAt(placement.SurfacePoint.x, placement.SurfacePoint.z, out var hit) ||
                Vector3.Distance(hit.point, placement.SurfacePoint) > .001f ||
                Vector3.Angle(hit.normal, placement.Normal) > .1f)
            { NoSurface++; return false; }
            if (Vector3.Angle(hit.normal, Vector3.up) > _options.maxSlope) { SlopeRejected++; return false; }
            var rotation = placement.Rotation;
            var half = placement.HalfSize;
            var footprint = Corners(new Bounds(Vector3.zero, half * 2)).Select(v => rotation * v).ToArray();
            placement.Radius = footprint.Max(v => new Vector2(v.x, v.z).magnitude);
            // 투영된 프랍 외곽과 가장자리 여유를 모두 실제 메시로 지지하는지 검사한다.
            var center = placement.Center;
            float reachX = footprint.Max(v => Mathf.Abs(v.x)) + _options.edgeMargin;
            float reachZ = footprint.Max(v => Mathf.Abs(v.z)) + _options.edgeMargin;
            for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                float px = center.x + x * reachX, pz = center.z + z * reachZ;
                float expectedY = hit.point.y - (hit.normal.x * (px - hit.point.x) + hit.normal.z * (pz - hit.point.z)) / Mathf.Max(.01f, hit.normal.y);
                if (!SurfaceAt(px, pz, out var support) || Mathf.Abs(support.point.y - expectedY) > _options.supportTolerance)
                { EdgeRejected++; return false; }
            }
            if (Clearance(placement) < _options.minimumGap) { SpacingRejected++; return false; }
            var checkHalf = Vector3.Max(Vector3.one * .01f, half + Vector3.one * _options.obstacleGap);
            foreach (var collider in Physics.OverlapBox(center, checkHalf, rotation, _options.obstacleMask, QueryTriggerInteraction.Ignore))
            {
                if (collider.gameObject.scene != _scene || _supportObjects.Contains(collider.gameObject)) continue;
                if (_options.overlapAllowance > 0 && IsRegisteredCollider(collider)) continue;
                ObstacleRejected++; return false;
            }
            return true;
        }

        float Clearance(PropPlacement p)
        {
            float distance = 100;
            foreach (var occupied in _occupied)
            {
                if (Mathf.Abs(occupied.y - p.SurfacePoint.y) > Mathf.Max(2f, p.HalfSize.y * 2f)) continue;
                float d = Vector2.Distance(new Vector2(p.Center.x, p.Center.z), new Vector2(occupied.center.x, occupied.center.z));
                float requiredDistance = (occupied.radius + p.Radius) * (1 - _options.overlapAllowance);
                distance = Mathf.Min(distance, d - requiredDistance);
            }
            return distance;
        }

        bool IsRegisteredCollider(Collider collider)
        {
            if (_registeredColliders.TryGetValue(collider, out bool registered)) return registered;
            registered = FindRegisteredPrefabRoot(collider.gameObject, _prefabSources) != null;
            _registeredColliders.Add(collider, registered);
            return registered;
        }

        void AddOccupied(PropPlacement p) => _occupied.Add(new Occupant { center = p.Center, radius = p.Radius, y = p.SurfacePoint.y });

        public PropPlacementBatch Generate(int count, string name, Vector3? brushCenter = null)
        {
            var batch = new PropPlacementBatch { Name = name, Requested = count };
            foreach (var placement in Search(count, brushCenter))
                if (placement != null) batch.Items.Add(placement);
            return batch;
        }

        internal IEnumerable<PropPlacement> Search(int count, Vector3? brushCenter)
        {
            if (_selected.Count == 0 || _palette.Count == 0 || _options.placementPercentage <= 0) yield break;
            if (_options.placementPercentage < 100)
            {
                // 요청마다 한 번 선택하고, 선택된 개수만 위치를 탐색한다.
                int selected = 0;
                for (int i = 0; i < count; i++)
                    if (_random.NextDouble() * 100 < _options.placementPercentage) selected++;
                count = selected;
            }
            int budget = Mathf.Min(250000, count * _options.attemptMultiplier);
            int placed = 0;
            PropPlacement best = null;
            float bestScore = float.NegativeInfinity;
            for (int attempt = 1; attempt <= budget && placed < count; attempt++)
            {
                if (TryPlacement(SamplePoint(brushCenter), out var placement))
                {
                    float gap = Clearance(placement);
                    float score = (1 - _options.clustering) * Mathf.Min(gap, _options.clusterRadius * 2) +
                        _options.clustering * (1f / (1 + Mathf.Max(0, gap))) + Next(0, .15f);
                    if (score > bestScore)
                    {
                        best = placement;
                        bestScore = score;
                    }
                }

                // 후보 하나마다 실행을 돌려주고, 후보 묶음의 평가가 끝날 때만 배치를 확정한다.
                if (attempt % 8 != 0 && attempt < budget)
                {
                    yield return null;
                    continue;
                }
                if (best != null)
                {
                    AddOccupied(best);
                    placed++;
                }
                yield return best;
                best = null;
                bestScore = float.NegativeInfinity;
            }
        }

        Vector2 SamplePoint(Vector3? brushCenter)
        {
            Vector2 point;
            if (brushCenter.HasValue)
            {
                float angle = Next(0, Mathf.PI * 2), radius = Mathf.Sqrt(Next(0, 1)) * _options.brushRadius;
                point = new Vector2(brushCenter.Value.x + Mathf.Cos(angle) * radius, brushCenter.Value.z + Mathf.Sin(angle) * radius);
            }
            else
            {
                float choice = Next(0, _area);
                var surface = _selected[_selected.Count - 1];
                foreach (var s in _selected) { choice -= s.bounds.size.x * s.bounds.size.z; if (choice <= 0) { surface = s; break; } }
                point = new Vector2(Next(surface.bounds.min.x, surface.bounds.max.x), Next(surface.bounds.min.z, surface.bounds.max.z));
            }
            if (_occupied.Count > 0 && Next(0, 1) < _options.clustering)
            {
                var anchor = _occupied[_random.Next(_occupied.Count)];
                float angle = Next(0, Mathf.PI * 2), radius = Mathf.Sqrt(Next(0, 1)) * _options.clusterRadius;
                var clustered = new Vector2(anchor.center.x + Mathf.Cos(angle) * radius, anchor.center.z + Mathf.Sin(angle) * radius);
                if (!brushCenter.HasValue || Vector2.Distance(clustered, new Vector2(brushCenter.Value.x, brushCenter.Value.z)) <= _options.brushRadius)
                    point = clustered;
            }
            return point;
        }

        public static List<GameObject> Commit(PropPlacementBatch batch, Scene scene, Transform parent)
        {
            var created = new List<GameObject>();
            if (batch.Items.Count == 0) return created;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(batch.Name);
            try
            {
                foreach (var item in batch.Items)
                {
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(item.Prefab, scene);
                    Undo.RegisterCreatedObjectUndo(instance, batch.Name);
                    instance.transform.SetPositionAndRotation(item.Position, item.Rotation);
                    instance.transform.localScale = item.Scale;
                    if (parent != null) Undo.SetTransformParent(instance.transform, parent, true, batch.Name);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
                    created.Add(instance);
                }
                Undo.CollapseUndoOperations(group);
                return created;
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);
                throw;
            }
        }
    }
}
