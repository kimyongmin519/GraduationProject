using System;
using System.Collections.Generic;
using System.Linq;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    public class DataManager : MonoBehaviour
    {
        [Serializable]
        public struct SaveData
        {
            public int Id;
            public string Data;
        }
        [Serializable]
        public struct DataCollection
        {
            public List<SaveData> Collection;
        }

        [SerializeField] private string prefKey = "saveData";
        
        private List<SaveData> _unUsedData = new List<SaveData>();
        [field:SerializeField] public GameEventChannelSO SystemChannel { get; private set; }

        private void Awake()
        {
            SystemChannel.AddListener<SavePrefEvent>(HandleSavePrefEvent);
            SystemChannel.AddListener<LoadPrefEvent>(HandleLoadPrefEvent);
        }

        private void OnDestroy()
        {
            SystemChannel.RemoveListener<SavePrefEvent>(HandleSavePrefEvent);
            SystemChannel.RemoveListener<LoadPrefEvent>(HandleLoadPrefEvent);
        }

        #region 세이브 관련 로직
        private string GetSceneSaveData()
        {
            IEnumerable<ISaveable> saveableObjects =
                FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<ISaveable>();
            
            List<SaveData> toSaveData = new List<SaveData>();
            foreach (ISaveable saveable in saveableObjects)
            {
                toSaveData.Add(new SaveData{Id = saveable.SaveId.Id, Data = saveable.GetSaveData()});
            }
            toSaveData.AddRange(_unUsedData);
            DataCollection dataCollection = new DataCollection{Collection = toSaveData};

            return JsonUtility.ToJson(dataCollection);
        }

        private void HandleSavePrefEvent(SavePrefEvent evt)
        {
            string saveData = GetSceneSaveData();
            PlayerPrefs.SetString(prefKey, saveData);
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
            IEnumerable<ISaveable> saveables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<ISaveable>();
            DataCollection parsedData = string.IsNullOrEmpty(json)
                ? new DataCollection() : JsonUtility.FromJson<DataCollection>(json);
            
            _unUsedData.Clear();

            if (parsedData.Collection != null)
            {
                foreach (SaveData saveData in parsedData.Collection)
                {
                    ISaveable saveable = saveables.FirstOrDefault(s => s.SaveId.Id == saveData.Id);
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

        [ContextMenu("Clear Pref Data")]
        public void ClearPrefData()
        {
            PlayerPrefs.DeleteKey(prefKey);
        }
    }
}
