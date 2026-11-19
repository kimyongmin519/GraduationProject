using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    [DefaultExecutionOrder(-1000)]
    public class DataManager : MonoBehaviour
    {
        [Serializable]
        public struct SaveData
        {
            public int Id;
            public string Key;
            public string Data;
        }
        [Serializable]
        public struct DataCollection
        {
            public List<SaveData> Collection;
        }

        [SerializeField] private string prefKey = "saveData";
        
        private List<SaveData> _unUsedData = new List<SaveData>();
        [field:SerializeField] public GameEventChannelSO DataChannel { get; private set; }

        private void Awake()
        {
            DataChannel.AddListener<SavePrefEvent>(HandleSavePrefEvent);
            DataChannel.AddListener<LoadPrefEvent>(HandleLoadPrefEvent);
        }

        private void OnDestroy()
        {
            DataChannel.RemoveListener<SavePrefEvent>(HandleSavePrefEvent);
            DataChannel.RemoveListener<LoadPrefEvent>(HandleLoadPrefEvent);
        }
        
        private void Start() => HandleLoadPrefEvent(SaveEvents.LoadPref);

        private void OnApplicationQuit()
        {
            // 전환 중에는 이전 씬의 저장이 이미 끝났다.
            if (SceneLoadManager.Instance?.IsLoading != true)
                SaveGame();
        }

        #region 세이브 관련 로직
        private string GetSceneSaveData()
        {
            IEnumerable<ISaveable> saveableObjects =
                FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ISaveable>();
            
            List<SaveData> toSaveData = new List<SaveData>();
            foreach (ISaveable saveable in saveableObjects)
            {
                if (saveable.SaveId == null) continue;
                toSaveData.Add(new SaveData
                {
                    Id = saveable.SaveId.Id,
                    Key = saveable.SaveId.SaveKey,
                    Data = saveable.GetSaveData()
                });
            }
            var sceneKeys = new HashSet<string>(toSaveData.Where(data => !string.IsNullOrEmpty(data.Key)).Select(data => data.Key));
            var sceneLegacyIds = new HashSet<int>(saveableObjects.Where(s => s.SaveId != null).Select(s => s.SaveId.LegacyId));
            toSaveData.AddRange(_unUsedData.Where(data => string.IsNullOrEmpty(data.Key)
                ? !sceneLegacyIds.Contains(data.Id) : !sceneKeys.Contains(data.Key)));
            DataCollection dataCollection = new DataCollection{Collection = toSaveData};

            return JsonUtility.ToJson(dataCollection);
        }

        private void HandleSavePrefEvent(SavePrefEvent evt) => SaveGame();

        private void SaveGame()
        {
            string saveData = GetSceneSaveData();
            PlayerPrefs.SetString(prefKey, saveData);
            PlayerPrefs.Save();
            Debug.Log($"Save Data: {saveData}");
        }
        #endregion

        #region 로드 관련 로직
        private void HandleLoadPrefEvent(LoadPrefEvent obj)
        {
            string loadJson = PlayerPrefs.GetString(prefKey, string.Empty);
            RestoreData(loadJson);
        }

        private void RestoreData(string json)
        {
            IEnumerable<ISaveable> saveables =
                FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ISaveable>();
            DataCollection parsedData = string.IsNullOrEmpty(json)
                ? new DataCollection() : JsonUtility.FromJson<DataCollection>(json);
            
            _unUsedData.Clear();

            if (parsedData.Collection != null)
            {
                foreach (SaveData saveData in parsedData.Collection)
                {
                    ISaveable saveable = saveables.FirstOrDefault(s => s.SaveId != null &&
                        (string.IsNullOrEmpty(saveData.Key)
                            ? s.SaveId.LegacyId == saveData.Id : s.SaveId.SaveKey == saveData.Key));
                    if (saveable != null)
                    {
                        saveable.RestoreData(saveData.Data);
                    }
                    else
                    {
                        _unUsedData.Add(saveData);
                    }
                }
            }
        }

        #endregion

        [ContextMenu("진행 데이터 전체 초기화")]
        public void ClearPrefData()
        {
            if (Application.isPlaying && SceneLoadManager.Instance?.IsLoading == true) return;

            PlayerPrefs.DeleteKey(prefKey);
            PlayerPrefs.Save();
            _unUsedData.Clear();

            // 씬 전환 매니저의 자동 저장을 건너뛰고 초기 상태로 돌아간다.
            if (Application.isPlaying)
                SceneManager.LoadScene(gameObject.scene.path);
        }
    }
}
