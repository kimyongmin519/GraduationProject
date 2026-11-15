using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    [CreateAssetMenu(fileName = "Player save data", menuName = "KymSO/System/Player save data", order = 0)]
    public class PlayerSaveDataSO : ISaveable
    {
        public SaveIdDataSO SaveId { get; private set; }
        public string GetSaveData()
        {
            return string.Empty;
        }

        public void RestoreData(string data)
        {
        }
    }
}