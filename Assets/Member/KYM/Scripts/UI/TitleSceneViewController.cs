using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [DisallowMultipleComponent]
    public sealed class TitleSceneViewController : MonoBehaviour
    {
        [Serializable]
        private struct SceneView
        {
            [Tooltip("프로젝트 창에서 씬의 경로 복사로 가져온 Assets/.../씬이름.unity 경로")]
            public string scenePath;
            public GameObject viewPrefab;
        }

        [SerializeField] private GameEventChannelSO dataChannel;
        [SerializeField] private LastGameplayScene lastGameplayScene;
        [Header("플레이 씬별 타이틀 배경")]
        [SerializeField] private SceneView[] views = Array.Empty<SceneView>();

        private GameObject _currentPrefab;
        private GameObject _instance;

        private void OnEnable()
        {
            dataChannel.AddListener<SaveRestoreCompletedEvent>(HandleRestoreCompleted);
            RefreshView();
        }

        private void OnDisable()
        {
            dataChannel.RemoveListener<SaveRestoreCompletedEvent>(HandleRestoreCompleted);
        }

        private void HandleRestoreCompleted(SaveRestoreCompletedEvent evt) => RefreshView();

        private void RefreshView()
        {
            GameObject prefab = FindView(lastGameplayScene.ScenePath);
            if (prefab == _currentPrefab) return;

            if (_instance != null) Destroy(_instance);
            _currentPrefab = prefab;
            _instance = prefab != null ? Instantiate(prefab, transform) : null;
        }

        private GameObject FindView(string scenePath)
        {
            if (string.IsNullOrEmpty(scenePath)) return null;

            foreach (SceneView view in views)
            {
                if (view.scenePath == scenePath) return view.viewPrefab;
            }
            return null;
        }
    }
}
