using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Editor
{
    public static class CanvasFadePrefabSetup
    {
        private readonly struct CanvasPrefabInfo
        {
            public string Path { get; }
            public CanvasType Type { get; }
            public bool StartVisible { get; }

            public CanvasPrefabInfo(string path, CanvasType type, bool startVisible)
            {
                Path = path;
                Type = type;
                StartVisible = startVisible;
            }
        }

        private static readonly CanvasPrefabInfo[] Prefabs =
        {
            new("Assets/Member/PJM/Prefabs/MainCanvas.prefab", CanvasType.Main, true),
            new("Assets/Member/PJM/Prefabs/PopupCanvas.prefab", CanvasType.Popup, false),
            new("Assets/Member/PJM/Prefabs/DebugCanvas.prefab", CanvasType.Debug, false)
        };

        [MenuItem("Tools/UI/Setup Managed Canvas Containers")]
        public static void SetupAll()
        {
            foreach (CanvasPrefabInfo info in Prefabs)
                SetupPrefab(info);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Canvas Fade] Main, Popup, Debug Canvas 설정을 완료했습니다.");
        }

        private static void SetupPrefab(CanvasPrefabInfo info)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(info.Path);
            try
            {
                Canvas canvas = root.GetComponent<Canvas>();
                if (canvas == null)
                {
                    Debug.LogWarning($"[Canvas Fade] Canvas가 없어 건너뜁니다: {info.Path}");
                    return;
                }

                RectTransform container = EnsureMainContainer(root.transform);
                MoveCanvasChildren(root.transform, container);
                ConfigureChildGroups(container);

                CanvasGroup group = container.GetComponent<CanvasGroup>();
                if (group == null)
                {
                    group = container.gameObject.AddComponent<CanvasGroup>();
                    group.alpha = info.StartVisible ? 1f : 0f;
                    group.interactable = info.StartVisible;
                    group.blocksRaycasts = info.StartVisible;
                }

                CanvasFadeTarget target = root.GetComponent<CanvasFadeTarget>();
                if (target == null)
                {
                    target = root.AddComponent<CanvasFadeTarget>();
                    SerializedObject newTarget = new(target);
                    newTarget.FindProperty("canvasType").enumValueIndex = (int)info.Type;
                    newTarget.FindProperty("startVisible").boolValue = info.StartVisible;
                    newTarget.ApplyModifiedPropertiesWithoutUndo();
                }

                SerializedObject serializedTarget = new(target);
                serializedTarget.FindProperty("mainContainerGroup").objectReferenceValue = group;
                serializedTarget.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, info.Path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ConfigureChildGroups(RectTransform mainContainer)
        {
            foreach (Transform descendant in mainContainer.GetComponentsInChildren<Transform>(true))
            {
                if (descendant == mainContainer || descendant.name == "MainContainer"
                    || !descendant.name.EndsWith("Container", System.StringComparison.Ordinal))
                    continue;

                if (descendant.TryGetComponent(out CanvasGroup containerGroup))
                    Object.DestroyImmediate(containerGroup, true);
            }

            foreach (Transform child in mainContainer)
            {
                if (!child.name.EndsWith("Container", System.StringComparison.Ordinal)
                    && !child.TryGetComponent(out CanvasGroup _))
                {
                    child.gameObject.AddComponent<CanvasGroup>();
                }
            }
        }

        private static RectTransform EnsureMainContainer(Transform canvasRoot)
        {
            Transform existing = canvasRoot.Find("MainContainer");
            RectTransform container = existing as RectTransform;
            if (container == null)
            {
                GameObject containerObject = new("MainContainer", typeof(RectTransform));
                containerObject.layer = canvasRoot.gameObject.layer;
                container = containerObject.GetComponent<RectTransform>();
                container.SetParent(canvasRoot, false);
            }

            container.anchorMin = Vector2.zero;
            container.anchorMax = Vector2.one;
            container.anchoredPosition = Vector2.zero;
            container.sizeDelta = Vector2.zero;
            container.localScale = Vector3.one;
            container.SetAsFirstSibling();
            return container;
        }

        private static void MoveCanvasChildren(Transform canvasRoot, RectTransform container)
        {
            List<Transform> children = new();
            for (int i = 0; i < canvasRoot.childCount; i++)
            {
                Transform child = canvasRoot.GetChild(i);
                if (child != container)
                    children.Add(child);
            }

            foreach (Transform child in children)
                child.SetParent(container, false);
        }
    }
}
