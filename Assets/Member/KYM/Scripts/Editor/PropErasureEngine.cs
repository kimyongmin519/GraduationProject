using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.Editor
{
    internal sealed class PropErasureEngine
    {
        private readonly Scene _scene;
        private readonly List<GameObject> _instances;
        private readonly System.Random _random;
        private readonly float _eraseProbability;
        private int _undoGroup = -1;
        public int ErasedCount { get; private set; }

        public PropErasureEngine(Scene scene, IEnumerable<PropPrefabEntry> entries, float erasePercentage = 100f, int seed = 12345)
        {
            _scene = scene;
            _random = new System.Random(seed);
            _eraseProbability = Mathf.Clamp01(erasePercentage / 100f);
            var prefabs = new HashSet<GameObject>(entries.Where(entry => entry.prefab != null &&
                PrefabUtility.IsPartOfPrefabAsset(entry.prefab)).Select(entry => entry.prefab));
            _instances = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>())
                .Where(t => t.gameObject.activeInHierarchy && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
                .Select(t => PropPlacementEngine.FindRegisteredPrefabRoot(t.gameObject, prefabs))
                .Where(instance => instance != null).Distinct().ToList();
        }

        public void Erase(Vector3 from, Vector3 to, float radius)
        {
            bool changed = false;
            for (int i = _instances.Count - 1; i >= 0; i--)
            {
                var instance = _instances[i];
                if (instance == null) { _instances.RemoveAt(i); continue; }
                if (HandleUtility.DistancePointLine(instance.transform.position, from, to) > radius) continue;
                // 같은 드래그에서 다시 지나가도 삭제 확률을 중복 적용하지 않는다.
                _instances.RemoveAt(i);
                if (_random.NextDouble() >= _eraseProbability) continue;
                if (_undoGroup < 0)
                {
                    Undo.IncrementCurrentGroup();
                    _undoGroup = Undo.GetCurrentGroup();
                    Undo.SetCurrentGroupName("프랍 브러시 지우기");
                }
                Undo.DestroyObjectImmediate(instance);
                ErasedCount++;
                changed = true;
            }
            if (changed) EditorSceneManager.MarkSceneDirty(_scene);
        }

        public void EndStroke()
        {
            if (_undoGroup < 0) return;
            Undo.CollapseUndoOperations(_undoGroup);
            _undoGroup = -1;
            Undo.IncrementCurrentGroup();
        }
    }
}
