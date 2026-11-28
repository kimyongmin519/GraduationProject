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
    public class SaveDataManager : MonoBehaviour
    {
        [Serializable]
        public struct SaveData
        {
            public int Id;
            public string Key;
            public string Data;
            public SaveCategoryEnum category;
        }
        [Serializable]
        public struct DataCollection //그냥 세이브 데이터들을 리스트업 시켜둔 구조체
        {
            public List<SaveData> Collection;
        }

        [SerializeField] private string prefKey = "saveData";
        
        private List<SaveData> _unUsedData = new List<SaveData>(); //세이브 저장기록은 있지만 지금 복원할 필요는 없는 애들을 넣는다.
        [field:SerializeField] public GameEventChannelSO DataChannel { get; private set; }
        [SerializeField] private SaveIdCategorySO saveIdCategory;

        private void Awake()
        {
            DataChannel.AddListener<SavePrefEvent>(HandleSavePrefEvent);
            DataChannel.AddListener<LoadPrefEvent>(HandleLoadPrefEvent);
            DataChannel.AddListener<ResetProgressEvent>(HandleResetProgress);
        }

        private void OnDestroy()
        {
            DataChannel.RemoveListener<SavePrefEvent>(HandleSavePrefEvent);
            DataChannel.RemoveListener<LoadPrefEvent>(HandleLoadPrefEvent);
            DataChannel.RemoveListener<ResetProgressEvent>(HandleResetProgress);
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
                if (saveable.SaveId == null || string.IsNullOrEmpty(saveable.SaveId.SaveKey)) continue;
                toSaveData.Add(new SaveData
                {
                    Id = saveable.SaveId.Id,
                    Key = saveable.SaveId.SaveKey,
                    Data = saveable.GetSaveData(),
                    category = saveable.SaveId.Category
                });
            }
            var sceneKeys = new HashSet<string>(toSaveData.Select(data => data.Key));
            toSaveData.AddRange(_unUsedData.Where(data => !string.IsNullOrEmpty(data.Key) && !sceneKeys.Contains(data.Key)));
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
                    if (string.IsNullOrEmpty(saveData.Key)) continue;

                    ISaveable saveable = saveables.FirstOrDefault(s => s.SaveId != null && s.SaveId.SaveKey == saveData.Key);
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
            DataChannel.RaiseEvent(SaveEvents.RestoreCompleted);
        }

        #endregion

        private void HandleResetProgress(ResetProgressEvent evt) => ResetProgress(evt.Category);

        public void ResetProgress(SaveCategoryEnum category) => ResetProgress(category, false);

        [ContextMenu("튜토리얼 제외 진행 데이터 초기화")]
        public void ResetProgressExceptTutorial() => ResetProgress(SaveCategoryEnum.Tutorial, true);

        private void ResetProgress(SaveCategoryEnum category, bool preserveCategory)
        {
            if (Application.isPlaying && SceneLoadManager.Instance?.IsLoading == true)
                return;
            
            string json = Application.isPlaying //런타임과 에디터상에 따라 로직을 구분짓기 위함
                ? GetSceneSaveData()
                : PlayerPrefs.GetString(prefKey, string.Empty);

            if (string.IsNullOrEmpty(json)) return; //비어있으면 겟아웃

            DataCollection collection = JsonUtility.FromJson<DataCollection>(json);
            if (collection.Collection == null) return;

            collection.Collection.RemoveAll(data =>
            {
                SaveCategoryEnum saveCategory =
                    saveIdCategory != null && saveIdCategory.TryGetCategory(data.Key, out SaveCategoryEnum currentCategory)
                        ? currentCategory
                        : data.category;

                return preserveCategory ? saveCategory != category : saveCategory == category;
            });
            
            PlayerPrefs.SetString(prefKey, JsonUtility.ToJson(collection));
            PlayerPrefs.Save();
            
            _unUsedData.Clear();
            
            ReloadAfterReset();
        }

        [ContextMenu("진행 데이터 전체 초기화")]
        public void ClearPrefData()
        {
            if (Application.isPlaying && SceneLoadManager.Instance?.IsLoading == true) return;

            PlayerPrefs.DeleteKey(prefKey);
            PlayerPrefs.Save();
            _unUsedData.Clear();

            ReloadAfterReset();
        }

        private void ReloadAfterReset()
        {
            if (!Application.isPlaying) return;

            SceneManager.LoadScene(gameObject.scene.path);
        }
    }
}
